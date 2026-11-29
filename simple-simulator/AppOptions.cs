using Net.Protocols.SSP;

namespace simple_simulator;

public class AppOptions
{
    public ProtocolVersion ProtocolVersion { get; set; } = ProtocolVersion.Ssp10;
    public uint ExcerciseId { get; set; } = 1;

    /// <summary>
    /// The time delta between simulation updates.
    /// This is the time step used in the simulation loop.
    /// Requirements say 50 Hz default
    /// </summary>
    public TimeSpan SimulationUpdateDelta { get; set; } = TimeSpan.FromSeconds(1 / 50.0);

}