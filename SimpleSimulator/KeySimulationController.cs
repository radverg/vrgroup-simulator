using Microsoft.Extensions.Hosting;

namespace SimpleSimulator;

public class ConsoleKeySimulationController(Simulator simulator) : BackgroundService, ISimulationController
{
    /// <summary>
    /// How often to check for a pressed key.
    /// Console.ReadKey blocks and cannot be cancelled, which would hang the shutdown, so we poll instead.
    /// </summary>
    private static readonly TimeSpan KeyPollInterval = TimeSpan.FromMilliseconds(20);

    public async Task ReadAndProcessKeys(CancellationToken stoppingToken)
    {
        void Left(SimulatedEntity e) => e.ChangeVelocityBy(Vec3.Left);
        void Right(SimulatedEntity e) => e.ChangeVelocityBy(Vec3.Right);
        void Up(SimulatedEntity e) => e.ChangeVelocityBy(Vec3.Up);
        void Down(SimulatedEntity e) => e.ChangeVelocityBy(Vec3.Down);
        void NoOp(SimulatedEntity e){ };

        // Without an interactive console (e.g. redirected input) there are no keys to read
        if (Console.IsInputRedirected)
            return;

        while (!stoppingToken.IsCancellationRequested)
        {
            if (!Console.KeyAvailable)
            {
                await Task.Delay(KeyPollInterval, stoppingToken);
                continue;
            }

            var input = Console.ReadKey(intercept: true);
            var direction = input.Key switch
            {
                ConsoleKey.LeftArrow => (Action<SimulatedEntity>)Left,
                ConsoleKey.RightArrow => Right,
                ConsoleKey.UpArrow => Up,
                ConsoleKey.DownArrow => Down,
                _ => NoOp
            };
            
            await simulator.ApplyToEntities(direction);
        }
    }

    protected override Task ExecuteAsync(CancellationToken stoppingToken) => ReadAndProcessKeys(stoppingToken);
}