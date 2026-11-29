using Microsoft.Extensions.Hosting;

namespace simple_simulator;

public class ConsoleKeySimulationController(Simulator simulator) : BackgroundService
{
    public async Task ReadAndProcessKeys()
    {
        void Left(SimulatedEntity e) => e.ChangeVelocityBy(Vec3.Left);
        void Right(SimulatedEntity e) => e.ChangeVelocityBy(Vec3.Right);
        void Up(SimulatedEntity e) => e.ChangeVelocityBy(Vec3.Up);
        void Down(SimulatedEntity e) => e.ChangeVelocityBy(Vec3.Down);
        void NoOp(SimulatedEntity e){ };
        
        while (true)
        {
            var input = await Task.Run(Console.ReadKey);
            var direction = input.Key switch
            {
                ConsoleKey.LeftArrow => (Action<SimulatedEntity>)Left,
                ConsoleKey.RightArrow => Right,
                ConsoleKey.UpArrow => Up,
                ConsoleKey.DownArrow => Down,
                _ => NoOp
            };
            
            simulator.ApplyToEntities(direction);
        }
    }

    protected override Task ExecuteAsync(CancellationToken stoppingToken) => ReadAndProcessKeys();
}