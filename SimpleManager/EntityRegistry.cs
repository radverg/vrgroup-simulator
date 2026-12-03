using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Net.Protocols.SSP;

namespace SimpleManager;

/// <summary>
/// Last known state of an entity and time when it was received
/// </summary>
public record TrackedEntity(EntityId Id, EntityStateUpdate State, DateTimeOffset LastUpdate);

/// <summary>
/// Keeps the list of active entities in the simulation, based on received entity state updates.
/// Notifies the user about entities entering and leaving the simulation.
/// </summary>
public class EntityRegistry(
    IOptions<EntityTrackingOptions> options,
    TimeProvider timeProvider,
    ILogger<EntityRegistry> logger)
{
    private readonly Dictionary<EntityId, TrackedEntity> _entities = new();

    /// <summary>
    /// Registry is accessed from networking and reporting services concurrently.
    /// Locking is designed for raw threads, not Tasks, that is where semaphore helps.
    /// </summary>
    private readonly SemaphoreSlim _semaphore = new(1, 1);

    public async Task ApplyStateUpdate(EntityStateUpdate update)
    {
        var id = EntityId.FromSspRecord(update.EntityId);

        await _semaphore.WaitAsync();
        try
        {
            if (update.IsActive == EntityIsActive.Deactivated)
            {
                // Deactivation of unknown entity is ignored, there is nothing to remove
                if (_entities.Remove(id))
                    logger.LogInformation("Entity {EntityId} [{Marking}] left the simulation", id, update.Marking);
                return;
            }

            if (!_entities.ContainsKey(id))
                logger.LogInformation("Entity {EntityId} [{Marking}] entered the simulation", id, update.Marking);

            _entities[id] = new TrackedEntity(id, update, timeProvider.GetUtcNow());
        }
        finally
        {
            _semaphore.Release();
        }
    }

    /// <summary>
    /// Requirement: entity is removed when no update is received within TIMEOUT_ESU
    /// </summary>
    public async Task RemoveTimedOut()
    {
        var oldestAllowedUpdate = timeProvider.GetUtcNow() - options.Value.TimeoutEsu;

        await _semaphore.WaitAsync();
        try
        {
            var timedOut = _entities.Values
                .Where(e => e.LastUpdate < oldestAllowedUpdate)
                .ToList();

            foreach (var entity in timedOut)
            {
                _entities.Remove(entity.Id);
                logger.LogInformation("Entity {EntityId} [{Marking}] left the simulation (no update for {Timeout})",
                    entity.Id, entity.State.Marking, options.Value.TimeoutEsu);
            }
        }
        finally
        {
            _semaphore.Release();
        }
    }

    /// <summary>
    /// The result is materialized, so it is not evaluated lazily outside the lock.
    /// </summary>
    public async Task<List<TrackedEntity>> GetActiveEntities()
    {
        await _semaphore.WaitAsync();
        try
        {
            return _entities.Values
                .OrderBy(e => e.Id.SimhostNumber)
                .ThenBy(e => e.Id.EntityNumber)
                .ToList();
        }
        finally
        {
            _semaphore.Release();
        }
    }
}
