using Microsoft.Extensions.Hosting;

namespace SimpleSimulator;

public class RandomVelocitySimulationController(Simulator simulator, Random randomizer) : BackgroundService, ISimulationController
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {
            // Flow given by requirements:
            // 1) 5 times every two seconds (10 seconds total) pick random velocity
            // 2) become stationary for 5 seconds
            // 3) repeat

            foreach (var _ in Enumerable.Range(0, 5))
            {
                await simulator.ApplyToEntities(e => e.AssumeRandomVelocity(randomizer));
                await Task.Delay(TimeSpan.FromSeconds(2), stoppingToken);
            }
            
            await simulator.ApplyToEntities(e => e.Stop());
            
            await Task.Delay(TimeSpan.FromSeconds(5), stoppingToken);
        }
    }
}