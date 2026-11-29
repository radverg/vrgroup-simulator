namespace simple_simulator;

public class StateReportOptions
{
    public TimeSpan HeartbeatEsu { get; set; } = TimeSpan.FromSeconds(2);
    public TimeSpan MinimumIntervalEsu { get; set; } = TimeSpan.FromMilliseconds(50);
}