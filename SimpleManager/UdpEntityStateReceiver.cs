using System.Net;
using System.Net.Sockets;
using Google.Protobuf;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Net.Protocols.SSP;

namespace SimpleManager;

/// <summary>
/// Receives SSP protocol units over UDP, validates them and passes entity state updates to the registry.
/// Invalid protocol units are discarded without affecting the state of any entity.
/// </summary>
public class UdpEntityStateReceiver(
    UdpClient udpClient,
    EntityRegistry registry,
    IOptions<AppOptions> appOptions,
    ILogger<UdpEntityStateReceiver> logger) : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        logger.LogInformation("Listening for SSP protocol units on {Endpoint}", udpClient.Client.LocalEndPoint);

        while (!stoppingToken.IsCancellationRequested)
        {
            var datagram = await udpClient.ReceiveAsync(stoppingToken);
            await ProcessDatagram(datagram.Buffer, datagram.RemoteEndPoint);
        }
    }

    private async Task ProcessDatagram(byte[] datagram, IPEndPoint sender)
    {
        ProtocolUnit pu;
        try
        {
            pu = ProtocolUnit.Parser.ParseFrom(datagram);
        }
        catch (InvalidProtocolBufferException e)
        {
            logger.LogWarning("Discarded datagram from {Sender}: deserialization failed ({Reason})", sender, e.Message);
            return;
        }

        var invalidReason = ProtocolUnitValidator.Validate(pu, appOptions.Value.ProtocolVersion);
        if (invalidReason is not null)
        {
            logger.LogWarning("Discarded protocol unit from {Sender}: {Reason}", sender, invalidReason);
            return;
        }

        // Only entities on the same exercise are of interest
        if (pu.Header.Exercise != appOptions.Value.ExerciseId)
        {
            logger.LogDebug("Ignored protocol unit from {Sender}: exercise {Exercise}", sender, pu.Header.Exercise);
            return;
        }

        switch (pu.PayloadCase)
        {
            case ProtocolUnit.PayloadOneofCase.EntityStateUpdate:
                await registry.ApplyStateUpdate(pu.EntityStateUpdate);
                break;
        }
    }
}
