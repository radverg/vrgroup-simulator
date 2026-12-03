using System.Net.Sockets;
using Google.Protobuf;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Options;
using Net.Protocols.SSP;

namespace SimpleSimulator;

/// <summary>
/// This reporter periodically sends the state of all entities in all sim hosts to a UDP endpoint.
/// It is separated into two intervals configured in the StateReportOptions:
///     1) Moving updates - faster
///     2) Stationary updates - slower, just a heartbeat to indicate the entity is still alive
/// </summary>
public class UdpStateReporter : BackgroundService
{
    private readonly IOptions<UdpTransmissionOptions> _udpOptions;
    private readonly IOptions<StateReportOptions> _stateReportOptions;
    private readonly Simulator _simulator;
    private readonly IOptions<AppOptions> _appOptions;
    private UdpClient _udpClient;

    public UdpStateReporter(
        IOptions<UdpTransmissionOptions> udpOptions,
        IOptions<StateReportOptions> stateReportOptions,
        Simulator simulator,
        IOptions<AppOptions> appOptions,
        UdpClient udpClient)
    {
        _udpOptions = udpOptions;
        _stateReportOptions = stateReportOptions;
        _simulator = simulator;
        _appOptions = appOptions;
        _udpClient = udpClient;
    }
    
    private async Task _LoopUpdates(CancellationToken stoppingToken, TimeSpan interval, Func<SimulatedEntity, bool> filter)
    {
        while (!stoppingToken.IsCancellationRequested)
        {
            var stateUpdates = (await _simulator.CollectEntityStateUpdates(filter))
                .Select(_CreateFullEntityUpdateMessage);


            var datagrams = stateUpdates.Select(EmitDatagram);
            await Task.WhenAll(datagrams);
            await Task.Delay(interval, stoppingToken);
        }
    }

    private Task<int> EmitDatagram(ProtocolUnit pu)
    {
        var datagram = pu.ToByteArray();
        return _udpClient.SendAsync(
            datagram,
            datagram.Length,
            _udpOptions.Value.Host,
            _udpOptions.Value.Port);
    }

    private ProtocolUnit _CreateFullEntityUpdateMessage(EntityStateUpdate e) =>
        new()
        {
            Header = new PUHeader()
            {
                ProtocolVersion = _appOptions.Value.ProtocolVersion,
                Exercise = _appOptions.Value.ExerciseId,
                PuType = PUType.EntityStateUpdate,
            },
            EntityStateUpdate = e
        };

    private static EntityStateUpdate DisableEntity(EntityStateUpdate e)
    {
        e.IsActive = EntityIsActive.Deactivated;
        return e;
    } 
        

    private Task LoopMovingUpdates(CancellationToken stoppingToken) => 
         _LoopUpdates(stoppingToken, _stateReportOptions.Value.MinimumIntervalEsu, e => e.IsMoving);

    private Task LoopStationaryUpdates(CancellationToken stoppingToken) => 
         _LoopUpdates(stoppingToken, _stateReportOptions.Value.HeartbeatEsu / 2, e => !e.IsMoving);

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        // Start both loops concurrently
        try
        {
            await Task.WhenAll(
                LoopMovingUpdates(stoppingToken),
                LoopStationaryUpdates(stoppingToken)
            );  
        }
        catch (OperationCanceledException)
        {
            // Expected on shutdown, continue to the final deactivation updates
        }

        // Before actually stopping, send final state update to indicate all entities are gone
        var finalStateUpdates = (await _simulator.CollectEntityStateUpdates(_ => true))
            .Select(DisableEntity)
            .Select(_CreateFullEntityUpdateMessage)
            .Select(EmitDatagram);
        
        await Task.WhenAll(finalStateUpdates);
    }
}