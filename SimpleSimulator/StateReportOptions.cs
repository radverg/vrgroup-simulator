using System.ComponentModel.DataAnnotations;

namespace SimpleSimulator;

public class StateReportOptions
{
    /// <summary>
    /// Requirements say stationary entity has to be reported at least once per two seconds
    /// </summary>
    public TimeSpan HeartbeatEsu { get; set; } = TimeSpan.FromSeconds(2);

    public TimeSpan MinimumIntervalEsu { get; set; } = TimeSpan.FromMilliseconds(50);
}
