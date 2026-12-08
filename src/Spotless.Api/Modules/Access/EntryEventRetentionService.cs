using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Spotless.Api.Data;

namespace Spotless.Api.Modules.Access;

/// <summary>
/// RODO: zdarzenia wjazdu (tablica = dana osobowa) trzymamy tylko przez okres przechowywania.
/// Co 6 godzin usuwa starsze wpisy.
/// </summary>
public class EntryEventRetentionService(
    IServiceScopeFactory scopeFactory,
    IOptions<AccessOptions> options,
    ILogger<EntryEventRetentionService> logger) : BackgroundService
{
    private static readonly TimeSpan Interval = TimeSpan.FromHours(6);

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        using var timer = new PeriodicTimer(Interval);
        do
        {
            await CleanUpAsync(stoppingToken);
        }
        while (await timer.WaitForNextTickAsync(stoppingToken));
    }

    private async Task CleanUpAsync(CancellationToken ct)
    {
        try
        {
            using var scope = scopeFactory.CreateScope();
            var db = scope.ServiceProvider.GetRequiredService<SpotlessDbContext>();
            var cutoff = DateTimeOffset.UtcNow.AddDays(-options.Value.EventRetentionDays);

            // ExecuteDelete omija change tracker, więc nie blokuje go EntryEventAppendOnlyInterceptor
            var deleted = await db.EntryEvents
                .Where(e => e.OccurredAt < cutoff)
                .ExecuteDeleteAsync(ct);

            if (deleted > 0)
                logger.LogInformation("Usunięto {Count} zdarzeń wjazdu starszych niż {Days} dni", deleted, options.Value.EventRetentionDays);
        }
        catch (OperationCanceledException) when (ct.IsCancellationRequested)
        {
            // zamykanie aplikacji
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Nie udało się usunąć starych zdarzeń wjazdu");
        }
    }
}
