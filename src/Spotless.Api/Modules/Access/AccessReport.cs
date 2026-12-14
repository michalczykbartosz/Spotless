using Spotless.Api.Data.Entities;

namespace Spotless.Api.Modules.Access;

public record AccessReport(
    DateTimeOffset From,
    DateTimeOffset To,
    int EntriesWithPermission,
    int AutomaticEntries,
    double? AutomaticShare,
    double Target,
    bool TargetMet,
    Dictionary<string, int> EntriesBySource,
    Dictionary<string, int> DenialsByReason);

/// <summary>
/// KPI-1 – udział automatycznych wjazdów (UAW):
/// wjazdy z ważnym uprawnieniem otwarte bez człowieka (LPR, aplikacja, PIN)
/// / wszystkie wjazdy z ważnym uprawnieniem (także przycisk strażnika i operator).
/// </summary>
public static class AccessReportCalculator
{
    public const double TargetShare = 0.99;

    private static readonly OpenSource[] AutomaticSources = [OpenSource.Lpr, OpenSource.App, OpenSource.Pin];

    public static AccessReport Calculate(IEnumerable<EntryEvent> entryGateEvents, DateTimeOffset from, DateTimeOffset to)
    {
        var events = entryGateEvents.ToList();

        var entries = events
            .Where(e => e.Result == EntryResult.Opened && e.PermissionId != null)
            .ToList();

        var automatic = entries.Count(e => e.Source is { } source && AutomaticSources.Contains(source));
        double? share = entries.Count == 0 ? null : Math.Round((double)automatic / entries.Count, 4);

        var bySource = entries
            .GroupBy(e => e.Source?.ToString() ?? "Unknown")
            .ToDictionary(g => g.Key, g => g.Count());

        var denials = events
            .Where(e => e.Result == EntryResult.Denied)
            .GroupBy(e => e.DenyReason ?? "Unknown")
            .ToDictionary(g => g.Key, g => g.Count());

        return new AccessReport(
            from, to, entries.Count, automatic, share, TargetShare,
            share >= TargetShare, bySource, denials);
    }
}
