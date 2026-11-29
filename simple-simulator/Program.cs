// See https://aka.ms/new-console-template for more information

using System.Net.Sockets;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using simple_simulator;

// There are many ways to set up the application, from primitive manual ones to more advanced ones.
// I picked involved application builder, which puts together several useful features:
// - configuration
// - dependency injection
// - logging
// - running background services

var builder = Host.CreateApplicationBuilder(args);
builder.Configuration.AddCommandLine(args);
builder.Logging.AddSimpleConsole();
builder.Services.AddOptions<UdpTransmissionOptions>()
    .Bind(builder.Configuration)
    .ValidateOnStart();

builder.Services.AddOptions<StateReportOptions>()
    .Bind(builder.Configuration)
    .ValidateOnStart();

builder.Services.AddSingleton<UdpClient>();
builder.Services.AddSingleton(Random.Shared);

builder.Services.AddHostedService<Simulator>();
builder.Services.AddHostedService<UdpStateReporter>();
builder.Services.AddHostedService<RandomVelocitySimulationController>();
builder.Services.AddHostedService<ConsoleKeySimulationController>();

var app = builder.Build();

var simulator = app.Services.GetRequiredService<Simulator>();
var randomizer = app.Services.GetRequiredService<Random>();

// Add simulated entities to the simulator
simulator.AddSimHost(
    new SimHost(1, [
        new SimulatedEntity(1, "Entity 1", new Vec3(0, 0, 0), new Vec3(1, 0, 0)),
        new SimulatedEntity(2, "Entity 2", new Vec3(10, 10, 0), new Vec3(-1, 0, 0)),
        new SimulatedEntity(3, "Entity 3", new Vec3(-5, -5, 0), new Vec3(0, 1, 0))
    ])
);

simulator.AddSimHost(
    new SimHost(2, [
        new SimulatedEntity(1, "Entity 4", new Vec3(5, 5, 0), new Vec3(0, -1, 0)),
        new SimulatedEntity(2, "Entity 5", new Vec3(-10, -10, 0), new Vec3(1, 1, 0))
    ])
);
    
await app.StartAsync();



