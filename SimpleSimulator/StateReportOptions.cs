using System.ComponentModel.DataAnnotations;

namespace SimpleSimulator;

public class StateReportOptions
{
    /// <summary>
    /// Requirements say stationary entity has to be reported at least once per two seconds
    /// </summary>
    [Range(typeof(TimeSpan), "00:00:00.001", "00:00:02")]
    public TimeSpan HeartbeatEsu { get; set; } = TimeSpan.FromSeconds(2);

    [Range(typeof(TimeSpan), "00:00:00.001", "00:01:00")]
    public TimeSpan MinimumIntervalEsu { get; set; } = TimeSpan.FromMilliseconds(50);
}
