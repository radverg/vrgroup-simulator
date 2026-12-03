using System.ComponentModel.DataAnnotations;

namespace SimpleManager;

public class EntityTrackingOptions
{
    /// <summary>
    /// Requirements say entity is removed when no update is received for 5 seconds
    /// </summary>
    [Range(typeof(TimeSpan), "00:00:00.001", "00:10:00")]
    public TimeSpan TimeoutEsu { get; set; } = TimeSpan.FromSeconds(5);

    /// <summary>
    /// Requirements say entities are written to console once per second
    /// </summary>
    [Range(typeof(TimeSpan), "00:00:00.001", "00:10:00")]
    public TimeSpan ReportInterval { get; set; } = TimeSpan.FromSeconds(1);
}
