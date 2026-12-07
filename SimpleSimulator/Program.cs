using System.Net.Sockets;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using SimpleSimulator;

// There are many ways to set up the application, from primitive manual ones to more advanced ones.
// I picked involved application builder, which puts together several useful features:
// - configuration
// - dependency injection
// - logging
// - running background services

// Has to be handled before the builder, command line configuration provider rejects unknown short switches
if (args.Any(a => a is "-h" or "--help"))
{
    HelpText.Write(Console.Out);
    return;
}

var builder = Host.CreateApplicationBuilder(args);
builder.Logging.AddSimpleConsole();
builder.Services.AddOptions<AppOptions>()
    .Bind(builder.Configuration)
    .ValidateDataAnnotations()
    .ValidateOnStart();

builder.Services.AddOptions<UdpTransmissionOptions>()
    .Bind(builder.Configuration)
    .ValidateDataAnnotations()
    .ValidateOnStart();

builder.Services.AddOptions<StateReportOptions>()
    .Bind(builder.Configuration)
    .ValidateDataAnnotations()
    .ValidateOnStart();

builder.Services.AddSingleton<UdpClient>();
builder.Services.AddSingleton(Random.Shared);

// Simulator is both a hosted service and a dependency of other services, so it has to be one shared instance
builder.Services.AddSingleton<Simulator>();
builder.Services.AddHostedService(sp => sp.GetRequiredService<Simulator>());
builder.Services.AddHostedService<UdpStateReporter>();

// Only one source of velocity changes may run, otherwise they would override each other.
// Registration happens before the container is built, so the option is read directly from configuration.
var control = builder.Configuration.Get<AppOptions>()!.Control;
        
Action registerInput = control switch
{
    SimulationControl.Keyboard => () => builder.Services.AddHostedService<ConsoleKeySimulationController>(),
    SimulationControl.Random => () => builder.Services.AddHostedService<RandomVelocitySimulationController>(),
    _ => throw new ArgumentOutOfRangeException()
};

registerInput();

var app = builder.Build();

var simulator = app.Services.GetRequiredService<Simulator>();
var randomizer = app.Services.GetRequiredService<Random>();

// Add randomly generated sim hosts with entities to the simulator.
// Numbers are assigned sequentially, so simulation addresses (simhost, entity) are unique.
string[] units = ["Alpha", "Bravo", "Charlie", "Delta", "Echo", "Foxtrot"];
string[] vehicles = ["M536", "T72", "BVP2", "Pandur", "Tatra 815"];

double RandomInRange(double min, double max) => min + randomizer.NextDouble() * (max - min);

var simHostCount = randomizer.Next(1, 4);
for (uint simHostNumber = 1; simHostNumber <= simHostCount; simHostNumber++)
{
    var entityCount = randomizer.Next(1, 5);
    var entities = Enumerable.Range(1, entityCount)
        .Select(entityNumber => new SimulatedEntity(
            (uint)entityNumber,
            $"{randomizer.GetItems(units, 1)[0]} četa {randomizer.GetItems(vehicles, 1)[0]}",
            new Vec3(RandomInRange(-10, 10), RandomInRange(-10, 10), 0),
            new Vec3(RandomInRange(-1, 1), RandomInRange(-1, 1), 0)))
        .ToList();

    simulator.AddSimHost(new SimHost(simHostNumber, entities));
}

await app.RunAsync();



