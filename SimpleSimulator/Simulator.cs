using System.Diagnostics;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Options;
using Net.Protocols.SSP;

namespace SimpleSimulator;

/// <summary>
/// Simulator's responsibility is to periodically update all entities in all sim hosts
///
/// Requirements do not specify simulation timing accuracy.
/// This implementation uses a simple loop with Task.Delay to achieve the desired update frequency.
/// This is not a high-precision timer, so the actual time between updates varies.
/// That is compensated by passing the actually elapsed time (measured by stopwatch) to the updates,
/// so the simulated time does not drift from the real time.
/// </summary>
public class Simulator(
    IOptions<AppOptions> options) : BackgroundService
{
    private readonly List<SimHost> _simHosts = new();
    
    /// <summary>
    /// Synchronization primitive to ensure that only one thread can update the entities at a time.
    /// Locking is designed for raw threads, not Tasks, that is where semaphore helps.
    /// </summary>
    private readonly SemaphoreSlim _semaphore = new(1, 1);

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        var stopwatch = Stopwatch.StartNew();

        while (!stoppingToken.IsCancellationRequested)
        {
            var delta = stopwatch.Elapsed;
            stopwatch.Restart();

            await ApplyToEntities(e => e.Update(delta));
            await Task.Delay(options.Value.SimulationUpdateDelta, stoppingToken);
        }
    }


    /// <summary>
    /// Reads entity states under the same lock as updates, so that no update is half-applied
    /// and filter result matches the collected state.
    /// The result is materialized, so it is not evaluated lazily outside the lock.
    /// </summary>
    public async Task<List<EntityStateUpdate>> CollectEntityStateUpdates(Func<SimulatedEntity, bool> filter)
    {
        await _semaphore.WaitAsync();
        try
        {
            return _simHosts
                .SelectMany(simHost => simHost.CollectEntityStateUpdates(filter))
                .ToList();
        }
        finally
        {
            _semaphore.Release();
        }
    }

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
        _semaphore.Wait();
        try
        {
            // Requirement: no two entities should have the same simulation address
            if (_simHosts.Any(h => h.SimhostNumber == simHost.SimhostNumber))
                throw new ArgumentException($"SimHost with number {simHost.SimhostNumber} already exists", nameof(simHost));

            _simHosts.Add(simHost);
        }
        finally
        {
            _semaphore.Release();
        }
    }
}