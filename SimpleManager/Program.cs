using System.Net;
using System.Net.Sockets;
using System.Text;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using SimpleManager;

// Same setup as the simulator, application builder puts together:
// - configuration (command line arguments included)
// - dependency injection
// - logging
// - running background services

// Markings may contain non-ASCII characters
Console.OutputEncoding = Encoding.UTF8;

var builder = Host.CreateApplicationBuilder(args);
builder.Logging.AddSimpleConsole(o =>
{
    o.SingleLine = true;
    o.TimestampFormat = "HH:mm:ss ";
});

builder.Services.AddOptions<AppOptions>()
    .Bind(builder.Configuration)
    .ValidateDataAnnotations()
    .ValidateOnStart();

builder.Services.AddOptions<UdpListenOptions>()
    .Bind(builder.Configuration)
    .ValidateDataAnnotations()
    .ValidateOnStart();

builder.Services.AddOptions<EntityTrackingOptions>()
    .Bind(builder.Configuration)
    .ValidateDataAnnotations()
    .ValidateOnStart();

builder.Services.AddSingleton(sp =>
{
    var udpOptions = sp.GetRequiredService<IOptions<UdpListenOptions>>().Value;
    return new UdpClient(new IPEndPoint(udpOptions.ResolveAddress(), udpOptions.Port));
});
builder.Services.AddSingleton(TimeProvider.System);
builder.Services.AddSingleton<EntityRegistry>();

builder.Services.AddHostedService<UdpEntityStateReceiver>();
builder.Services.AddHostedService<ConsoleEntityReporter>();

var app = builder.Build();

await app.RunAsync();
