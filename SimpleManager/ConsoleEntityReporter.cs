using System.Globalization;
using System.Text;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Options;
using Net.Protocols.SSP;

namespace SimpleManager;

/// <summary>
/// Periodically writes all active entities into console
/// </summary>
public class ConsoleEntityReporter(
    EntityRegistry registry,
    IOptions<EntityTrackingOptions> options,
    TimeProvider timeProvider) : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {
            // Timeouts are checked before each report, so a timed out entity is never displayed.
            // Removal itself happens at most one report interval after the timeout expired.
            await registry.RemoveTimedOut();

            var entities = await registry.GetActiveEntities();
            Console.Write(FormatReport(entities));

            await Task.Delay(options.Value.ReportInterval, stoppingToken);
        }
    }

    private string FormatReport(List<TrackedEntity> entities)
    {
        var report = new StringBuilder();
        report.AppendLine($"--- {timeProvider.GetLocalNow():HH:mm:ss} Active entities: {entities.Count} ---");

        foreach (var entity in entities)
        {
            report.AppendLine(FormatEntity(entity));
        }

        return report.ToString();
    }

    private static string FormatEntity(TrackedEntity entity) =>
        $"EntityID {entity.Id}, " +
        $"Pos {FormatVector(entity.State.EntityPosition)}, " +
        $"IsMoving ({FormatIsMoving(entity.State.IsMoving)}), " +
        $"Marking [{entity.State.Marking}]";

    private static string FormatVector(VectorRecord? vector) =>
        vector is null
            ? "(-)"
            : string.Create(CultureInfo.InvariantCulture, $"({vector.X:F2}; {vector.Y:F2}; {vector.Z:F2})");

    private static string FormatIsMoving(EntityIsMoving isMoving) =>
        isMoving switch
        {
            EntityIsMoving.Moving => "true",
            EntityIsMoving.Stationary => "false",
            _ => "unknown"
        };
}
