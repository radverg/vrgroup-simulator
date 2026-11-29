using System.Collections;
using Net.Protocols.SSP;

namespace simple_simulator;

/// <summary>
/// Groups entities under identified container
/// </summary>
public class SimHost(uint simhostNumber, List<SimulatedEntity> simulatedEntities) : IEnumerable<SimulatedEntity>
{
    public uint SimhostNumber { get; } = simhostNumber;
    
    public IEnumerable<EntityStateUpdate> CollectEntityStateUpdates(Func<SimulatedEntity, bool> filter) => 
        simulatedEntities
            .Where(filter)
            .Select(e => e.GetStateUpdate(SimhostNumber));

    public IEnumerator<SimulatedEntity> GetEnumerator() => simulatedEntities.GetEnumerator();
    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
}