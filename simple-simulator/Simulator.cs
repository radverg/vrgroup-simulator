using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Options;
using Net.Protocols.SSP;

namespace simple_simulator;

/// <summary>
/// Simulator's responsibility is to periodically update all entities in all sim hosts
///
/// Requirements do not specify simulation timing accuracy.
/// This implementation uses a simple loop with Task.Delay to achieve the desired update frequency.
/// This is not a high-precision timer, but I consider it sufficient for the purpose of this simulator.
/// 
/// </summary>
public class Simulator(
    IOptions<AppOptions> options) : BackgroundService
{
    private readonly List<SimHost> _simHosts = new();
    
    /// <summary>
    /// Synchronization primitive to ensure that only one thread can update the entities at a time.
    /// Locking is designed for raw threads, not Tasks, that is where semaphore helps.
    /// </summary>
    private SemaphoreSlim _semaphore = new(1, 1);

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {
            await ApplyToEntities(e => e.Update(options.Value.SimulationUpdateDelta));
            await Task.Delay(options.Value.SimulationUpdateDelta, stoppingToken);
        }
    }


    public IEnumerable<EntityStateUpdate> CollectEntityStateUpdates(Func<SimulatedEntity, bool> filter) => 
        _simHosts.SelectMany(e => e.CollectEntityStateUpdates(filter));
    
    public async Task ApplyToEntities(Action<SimulatedEntity> action)
    {
        // Only one invocation of this methods runs at a time, avoiding race conditions on the entities.
        await _semaphore.WaitAsync();
        try
        {
            foreach (var entity in _simHosts.SelectMany(simHost => simHost))
            {
                action(entity);
            }
        }
        finally
        {
            _semaphore.Release();
        }
    }
    
    public void AddSimHost(SimHost simHost)
    {
        // TODO - semaphore here?
        _simHosts.Add(simHost);
    }
}