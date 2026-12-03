using Net.Protocols.SSP;

namespace SimpleManager;

/// <summary>
/// Unique identification of entity in simulation, combination of SimHost number and entity number
/// </summary>
public readonly record struct EntityId(uint SimhostNumber, uint EntityNumber)
{
    public static EntityId FromSspRecord(SimulationAddressRecord record) =>
        new(record.SimhostNumber, record.EntityNumber);

    public override string ToString() => $"({SimhostNumber}.{EntityNumber})";
}
