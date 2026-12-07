namespace SimpleSimulator;

public static class HelpText
{
    public static void Write(TextWriter target)
    {
        target.Write(
            """
            Usage: SimpleSimulator [--<Option> <value>]...

            Options (can also be set via appsettings.json or environment variables):
              --Control <Random|Keyboard>      Source of velocity changes (default: Random)
              --ExerciseId <uint>              Exercise identifier (default: 1)
              --ProtocolVersion <Ssp10>        Protocol version (default: Ssp10)
              --SimulationUpdateDelta <time>   Time between simulation updates (default: 00:00:00.02)
              --Host <address>                 UDP destination host (default: 127.0.0.1)
              --Port <1-65535>                 UDP destination port (default: 30000)
              --HeartbeatEsu <time>            Max interval between state updates of a stationary entity (default: 00:00:02)
              --MinimumIntervalEsu <time>      Min interval between state updates of an entity (default: 00:00:00.05)
              -h, --help                       Show this help

            Time values use TimeSpan format [d.]hh:mm:ss[.fff].
            Example: SimpleSimulator --Control Keyboard --Port 30001 
            """);
    }
}