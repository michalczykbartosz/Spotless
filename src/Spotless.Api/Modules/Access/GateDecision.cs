using Spotless.Api.Data.Entities;

namespace Spotless.Api.Modules.Access;

/// <summary>Odczyt kamery przy bramie.</summary>
public record PlateRead(string Plate, int Confidence, DateTimeOffset At);

public enum DenyReason { LowConfidence, NoPermission, Revoked, OutsideWindow, AlreadyInside, TooFar }

public record GateDecision(bool Open, AccessPermission? Permission, DenyReason? Reason, string? Message)
{
    public static GateDecision Allow(AccessPermission? permission) => new(true, permission, null, null);
    public static GateDecision Deny(DenyReason reason, string message, AccessPermission? permission = null) =>
        new(false, permission, reason, message);
}

/// <summary>
/// Decyzja o otwarciu szlabanu (WF-02). Czysta logika bez bazy danych,
/// żeby dało się ją łatwo testować i docelowo uruchamiać na kontrolerze przy bramie.
/// </summary>
public static class GateDecisionRules
{
    private static readonly TimeZoneInfo LocalZone = FindLocalZone();

    public static GateDecision Decide(
        AccessDirection direction,
        PlateRead read,
        IEnumerable<AccessPermission> permissions,
        int confidenceThreshold)
    {
        var plate = PlateNumber.Normalize(read.Plate);
        var matching = permissions.Where(p => p.PlateNumber == plate).ToList();

        // RB-03: wyjazd jest zawsze dozwolony
        if (direction == AccessDirection.Exit)
        {
            var parked = matching.FirstOrDefault(p => p.Presence == VehiclePresence.Inside) ?? matching.FirstOrDefault();
            return GateDecision.Allow(parked);
        }

        // RB-04: najpierw pewność odczytu – przy słabym odczycie nie ufamy numerowi
        if (read.Confidence < confidenceThreshold)
            return GateDecision.Deny(DenyReason.LowConfidence,
                "Nie udało się pewnie odczytać tablicy. Otwórz szlaban w aplikacji.");

        var active = matching.Where(p => p.Status == PermissionStatus.Active).ToList();
        if (active.Count == 0)
        {
            return matching.Any(p => p.Status == PermissionStatus.Revoked)
                ? GateDecision.Deny(DenyReason.Revoked, "Rezerwacja została anulowana.")
                : GateDecision.Deny(DenyReason.NoPermission, "Brak rezerwacji dla tej tablicy.");
        }

        // RB-01: okno wjazdu (granice włącznie)
        var at = read.At.ToUniversalTime();
        var inWindow = active.Where(p => p.EntryFrom <= at && at <= p.EntryTo).ToList();
        if (inWindow.Count == 0)
        {
            var next = active.Where(p => p.EntryFrom > at).OrderBy(p => p.EntryFrom).FirstOrDefault();
            return next is not null
                ? GateDecision.Deny(DenyReason.OutsideWindow, $"Wjazd możliwy od {ToLocal(next.EntryFrom):HH:mm}.", next)
                : GateDecision.Deny(DenyReason.OutsideWindow, "Okno wjazdu dla tej rezerwacji już minęło.", active[0]);
        }

        // RB-02: jeden wjazd naraz
        var outside = inWindow.FirstOrDefault(p => p.Presence == VehiclePresence.Outside);
        if (outside is null)
            return GateDecision.Deny(DenyReason.AlreadyInside, "Pojazd jest już na parkingu.", inWindow[0]);

        return GateDecision.Allow(outside);
    }

    private static DateTimeOffset ToLocal(DateTimeOffset time) => TimeZoneInfo.ConvertTime(time, LocalZone);

    private static TimeZoneInfo FindLocalZone()
    {
        foreach (var id in new[] { "Europe/Warsaw", "Central European Standard Time" })
        {
            if (TimeZoneInfo.TryFindSystemTimeZoneById(id, out var zone))
                return zone;
        }
        return TimeZoneInfo.Utc;
    }
}
