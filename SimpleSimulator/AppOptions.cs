using System.ComponentModel.DataAnnotations;
using Net.Protocols.SSP;

namespace SimpleSimulator;

/// <summary>
/// Source of entity velocity changes
/// </summary>
public enum SimulationControl
{
    /// <summary> Basic version - velocity changed randomly </summary>
    Random,

    /// <summary> Advanced version - velocity changed by cursor keys </summary>
    Keyboard
}

public class AppOptions
{
    [AllowedValues(ProtocolVersion.Ssp10)]
    public ProtocolVersion ProtocolVersion { get; set; } = ProtocolVersion.Ssp10;

    public uint ExerciseId { get; set; } = 1;

    [EnumDataType(typeof(SimulationControl))]
    public SimulationControl Control { get; set; } = SimulationControl.Random;

    /// <summary>
    /// The intended time between simulation updates.
    /// Updates themselves receive the actually elapsed time, which may be slightly longer.
    /// Requirements say 50 Hz default
    /// </summary>
    [Range(typeof(TimeSpan), "00:00:00.001", "00:01:00")]
    public TimeSpan SimulationUpdateDelta { get; set; } = TimeSpan.FromSeconds(1 / 50.0);

}
