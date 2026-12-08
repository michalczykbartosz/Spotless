using Spotless.Api.Data.Entities;

namespace Spotless.Api.Modules.Search;

/// <summary>
/// Reguły Osoby 1 (Wiktor) bez bazy danych – łatwe do testowania.
/// Źródła: analiza RB-01…RB-05 oraz spotkania 04.11 (cena, jeden kalendarz) i 19.11 (blokada 5 min, bufor, domyślny przedział).
/// </summary>
public static class SearchRules
{
    public static readonly TimeSpan Quarter = TimeSpan.FromMinutes(15);
    public static readonly TimeSpan MinDuration = TimeSpan.FromMinutes(30);
    public static readonly TimeSpan MaxDuration = TimeSpan.FromHours(24);
    /// <summary>19.11: domyślnie najbliższy kwadrans + 2 h.</summary>
    public static readonly TimeSpan DefaultDuration = TimeSpan.FromHours(2);
    /// <summary>RB-04: najdalej 30 dni naprzód. Adrian ma w analizie 7 dni – do ustalenia w grupie.</summary>
    public static readonly TimeSpan BookingHorizon = TimeSpan.FromDays(30);
    /// <summary>RB-02, 19.11: blokada miejsca na czas płatności.</summary>
    public static readonly TimeSpan HoldDuration = TimeSpan.FromMinutes(5);
    /// <summary>RB-05, 04.11: opłata serwisowa (wartość robocza).</summary>
    public const decimal ServiceFee = 2m;
    public const int MaxResults = 20;
    public const int DefaultRadiusM = 1000;
    /// <summary>19.11: dojście = odległość w linii prostej × 1,3.</summary>
    public const double WalkingFactor = 1.3;
    private const double WalkingMetersPerMinute = 5000 / 60.0; // 5 km/h

    /// <summary>RB-04: „na teraz” zaczyna się od najbliższego kwadransa (16:52 → 17:00, 17:00 → 17:00).</summary>
    public static DateTimeOffset NextQuarter(DateTimeOffset now)
    {
        var q = Quarter.Ticks;
        return new DateTimeOffset((now.UtcTicks + q - 1) / q * q, TimeSpan.Zero).ToOffset(now.Offset);
    }

    /// <summary>RB-04: zwraca komunikat dla kierowcy albo null, gdy przedział jest poprawny.</summary>
    public static string? ValidateInterval(DateTimeOffset from, DateTimeOffset to, DateTimeOffset now)
    {
        if (to <= from) return "Koniec musi być po początku.";
        if (from.UtcTicks % Quarter.Ticks != 0 || to.UtcTicks % Quarter.Ticks != 0)
            return "Godziny muszą być pełnymi kwadransami (np. 17:00, 17:15).";
        if (to - from < MinDuration) return "Rezerwacja trwa co najmniej 30 minut.";
        if (to - from > MaxDuration) return "Rezerwacja trwa najwyżej 24 godziny.";
        if (from < NextQuarter(now)) return "Początek nie może być w przeszłości.";
        if (from > now + BookingHorizon) return "Można rezerwować najdalej 30 dni naprzód.";
        return null;
    }

    /// <summary>RB-05: stawka × czas + opłata serwisowa, np. 8 zł/h × 4 h + 2 zł = 34,00 zł. Kaucja osobno (04.11).</summary>
    public static decimal TotalPrice(decimal hourlyRate, DateTimeOffset from, DateTimeOffset to) =>
        Math.Round(hourlyRate * (decimal)(to - from).TotalMinutes / 60m + ServiceFee, 2);

    /// <summary>Czas dojścia pieszo w minutach (np. 350 m → 5 min).</summary>
    public static int WalkMinutes(double distanceM) =>
        Math.Max(1, (int)Math.Round(distanceM * WalkingFactor / WalkingMetersPerMinute));

    /// <summary>RB-02: blokada liczy się tylko przez 5 min od utworzenia; opłacona i trwająca – zawsze.</summary>
    public static bool Occupies(Reservation r, DateTimeOffset now) =>
        r.Status is ReservationStatus.Paid or ReservationStatus.Active
        || (r.Status == ReservationStatus.PendingPayment && r.CreatedAt + HoldDuration > now);

    /// <summary>
    /// RB-01 + RB-03 (bufor wg spotkania 19.11: koniec rezerwacji + bufor właściciela ≤ następne zdarzenie).
    /// Miejsce jest wolne, gdy jedno okno „dostępne” obejmuje cały przedział razem z buforem,
    /// nie ma blokady właściciela w tym czasie i żadna rezerwacja (z buforem) na nie nie nachodzi.
    /// </summary>
    public static bool IsFree(
        DateTimeOffset from, DateTimeOffset to, int bufferMinutes,
        IEnumerable<AvailabilityWindow> windows, IEnumerable<Reservation> reservations, DateTimeOffset now)
    {
        var buffer = TimeSpan.FromMinutes(bufferMinutes);
        var end = to + buffer;
        // shortcut: RecurrenceRule ignorujemy i nie sklejamy sąsiednich okien – Os. 2/3 muszą zapisywać
        // konkretne okna; zmienić, gdy ustalimy format kalendarza.
        return windows.Any(w => w.Kind == AvailabilityKind.Available && w.From <= from && w.To >= end)
               && !windows.Any(w => w.Kind == AvailabilityKind.Blocked && w.From < end && w.To > from)
               && !reservations.Any(r => Occupies(r, now) && r.StartsAt < end && r.EndsAt + buffer > from);
    }
}
