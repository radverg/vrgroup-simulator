using System.ComponentModel.DataAnnotations;
using Net.Protocols.SSP;

namespace SimpleManager;

public class AppOptions
{
    /// <summary>
    /// Protocol version supported by this application, protocol units with other version are discarded
    /// </summary>
    [AllowedValues(ProtocolVersion.Ssp10)]
    public ProtocolVersion ProtocolVersion { get; set; } = ProtocolVersion.Ssp10;

    /// <summary>
    /// Only entities participating in this exercise are displayed
    /// </summary>
    public uint ExerciseId { get; set; } = 1;
}
