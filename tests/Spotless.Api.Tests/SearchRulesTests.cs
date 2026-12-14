using Spotless.Api.Data.Entities;
using Spotless.Api.Modules.Search;

namespace Spotless.Api.Tests;

/// <summary>
/// Przypadki z analizy Osoby 1 (kryteria akceptacji): miejsce M-17, reguła B2B pt 17:00–pn 7:00,
/// stawka 8 zł/h, rezerwacja R-1024 pt 17:00–21:00, bufor 15 min, wyszukiwanie w czwartek 9:58:20.
/// </summary>
public class SearchRulesTests
{
    private static readonly TimeSpan Warsaw = TimeSpan.FromHours(1); // grudzień – czas zimowy
    private static readonly DateTimeOffset ThursdayMorning = new(2026, 12, 10, 9, 58, 20, Warsaw);

    private static DateTimeOffset Friday(int hour, int minute = 0) => new(2026, 12, 11, hour, minute, 0, Warsaw);
    private static DateTimeOffset Monday(int hour, int minute = 0) => new(2026, 12, 14, hour, minute, 0, Warsaw);

    private static readonly AvailabilityWindow B2BWindow = new()
    {
        From = Friday(17), To = Monday(7), Kind = AvailabilityKind.Available, Source = AvailabilitySource.CompanyRule,
    };

    private static Reservation R1024(ReservationStatus status = ReservationStatus.Paid, DateTimeOffset? createdAt = null) => new()
    {
        StartsAt = Friday(17), EndsAt = Friday(21), Status = status, CreatedAt = createdAt ?? ThursdayMorning,
    };

    private static bool IsFree(DateTimeOffset from, DateTimeOffset to, params Reservation[] reservations) =>
        SearchRules.IsFree(from, to, 15, [B2BWindow], reservations, ThursdayMorning);

    [Fact]
    public void Total_price_is_rate_times_hours_plus_service_fee() =>
        Assert.Equal(34.00m, SearchRules.TotalPrice(8m, Friday(17), Friday(21)));

    /// <summary>RB-05: najkrótsza rezerwacja (30 min) – 8 zł/h × 0,5 h + 2 zł = 6,00 zł.</summary>
    [Fact]
    public void Price_for_30_minutes_is_half_rate_plus_service_fee() =>
        Assert.Equal(6.00m, SearchRules.TotalPrice(8m, Friday(17), Friday(17, 30)));

    [Fact]
    public void Walk_time_for_350_m_is_5_minutes() =>
        Assert.Equal(5, SearchRules.WalkMinutes(350));

    /// <summary>WF-01: 1000 m × 1,3 = 1300 m przy 5 km/h = 15,6 min → 16 min.</summary>
    [Fact]
    public void Walk_time_for_1_km_is_16_minutes() =>
        Assert.Equal(16, SearchRules.WalkMinutes(1000));

    [Theory]
    [InlineData(16, 52, 17, 0)]
    [InlineData(17, 0, 17, 0)]
    [InlineData(17, 1, 17, 15)]
    public void Now_rounds_up_to_next_quarter(int hour, int minute, int expectedHour, int expectedMinute) =>
        Assert.Equal(Friday(expectedHour, expectedMinute), SearchRules.NextQuarter(Friday(hour, minute)));

    [Fact]
    public void One_second_after_quarter_rounds_up_to_next_quarter() =>
        Assert.Equal(Friday(17), SearchRules.NextQuarter(Friday(16, 45).AddSeconds(1)));

    [Fact]
    public void Spot_is_free_when_interval_fits_b2b_window() =>
        Assert.True(IsFree(Friday(17), Friday(21)));

    [Fact]
    public void Spot_is_not_free_when_interval_starts_before_window() =>
        Assert.False(IsFree(Friday(16, 45), Friday(21)));

    [Fact]
    public void Reservation_must_end_buffer_before_window_ends() // 19.11: koniec ≥ 15 min przed otwarciem firmy
    {
        Assert.True(IsFree(Monday(5, 30), Monday(6, 45)));
        Assert.False(IsFree(Monday(6), Monday(7)));
    }

    [Theory]
    [InlineData(21, 30, true)]
    [InlineData(21, 15, true)]   // 19.11: koniec R-1024 21:00 + bufor 15 min (w analizie było dopiero 21:30)
    [InlineData(21, 0, false)]
    public void Next_reservation_starts_after_buffer(int hour, int minute, bool expected) =>
        Assert.Equal(expected, IsFree(Friday(hour, minute), Friday(23), R1024()));

    [Fact]
    public void Reservation_must_end_buffer_before_next_one_starts()
    {
        var later = new Reservation { StartsAt = Friday(23), EndsAt = Friday(23).AddHours(2), Status = ReservationStatus.Paid };

        Assert.True(IsFree(Friday(21), Friday(22, 45), later));
        Assert.False(IsFree(Friday(21), Friday(23), later));
    }

    [Fact]
    public void Cancelled_reservation_does_not_block() =>
        Assert.True(IsFree(Friday(17), Friday(21), R1024(ReservationStatus.Cancelled)));

    [Fact]
    public void Hold_blocks_spot_only_for_5_minutes()
    {
        Assert.False(IsFree(Friday(17), Friday(21), R1024(ReservationStatus.PendingPayment, ThursdayMorning.AddMinutes(-4))));
        Assert.True(IsFree(Friday(17), Friday(21), R1024(ReservationStatus.PendingPayment, ThursdayMorning.AddMinutes(-5))));
    }

    [Fact]
    public void Owner_block_inside_interval_or_buffer_hides_spot()
    {
        var block = new AvailabilityWindow { From = Friday(21, 10), To = Friday(22), Kind = AvailabilityKind.Blocked };
        Assert.False(SearchRules.IsFree(Friday(17), Friday(21), 15, [B2BWindow, block], [], ThursdayMorning));
        Assert.True(SearchRules.IsFree(Friday(17), Friday(20, 45), 15, [B2BWindow, block], [], ThursdayMorning));
    }

    [Theory]
    [InlineData(17, 0, 21, 0, null)]
    [InlineData(16, 50, 21, 0, "kwadrans")]
    [InlineData(17, 0, 17, 15, "30 minut")]
    [InlineData(17, 0, 16, 0, "po początku")]
    [InlineData(17, 0, 17, 30, null)]            // RB-04: dokładnie 30 min – dozwolone
    [InlineData(17, 0, 17, 0, "po początku")]    // koniec = początek
    [InlineData(17, 0, 21, 10, "kwadrans")]      // pełny początek, koniec poza kwadransem
    public void Validates_interval(int fromH, int fromM, int toH, int toM, string? expectedError)
    {
        var error = SearchRules.ValidateInterval(Friday(fromH, fromM), Friday(toH, toM), ThursdayMorning);

        if (expectedError is null) Assert.Null(error);
        else Assert.Contains(expectedError, error);
    }

    [Fact]
    public void Rejects_too_long_past_and_too_far_intervals()
    {
        Assert.Contains("24 godziny", SearchRules.ValidateInterval(Friday(17), Friday(17).AddHours(25), ThursdayMorning));
        Assert.Contains("przeszłości", SearchRules.ValidateInterval(Friday(17), Friday(21), now: Friday(17, 1)));
        Assert.Contains("30 dni", SearchRules.ValidateInterval(Friday(17).AddDays(31), Friday(21).AddDays(31), ThursdayMorning));
    }

    /// <summary>RB-04: granice długości (SRS 03: od 30 min do 24 h) – 24 h przez północ dozwolone, kwadrans dłużej już nie.</summary>
    [Fact]
    public void Exactly_24_hours_is_allowed_but_24_hours_15_minutes_is_not()
    {
        Assert.Null(SearchRules.ValidateInterval(Friday(17), Friday(17).AddDays(1), ThursdayMorning));
        Assert.Contains("24 godziny", SearchRules.ValidateInterval(Friday(17), Friday(17, 15).AddDays(1), ThursdayMorning));
    }

    [Fact]
    public void Start_one_second_off_quarter_is_rejected() =>
        Assert.Contains("kwadrans", SearchRules.ValidateInterval(Friday(17).AddSeconds(1), Friday(21), ThursdayMorning));

    /// <summary>19.11: „na teraz” od najbliższego kwadransu – wcześniejszy kwadrans to już przeszłość, nawet o 1 s.</summary>
    [Fact]
    public void Start_may_be_next_quarter_but_not_one_second_in_past()
    {
        Assert.Null(SearchRules.ValidateInterval(Friday(17), Friday(21), now: Friday(16, 52)));
        Assert.Contains("przeszłości", SearchRules.ValidateInterval(Friday(17), Friday(21), now: Friday(17).AddSeconds(1)));
    }

    /// <summary>RB-04: horyzont ze stałej (30 vs 7 dni – do ustalenia w grupie), więc test przeżyje tę decyzję.</summary>
    [Fact]
    public void Start_may_be_exactly_at_booking_horizon_but_not_a_quarter_later()
    {
        var now = Friday(17);
        var last = now + SearchRules.BookingHorizon;

        Assert.Null(SearchRules.ValidateInterval(last, last.AddHours(1), now));
        Assert.Contains("naprzód", SearchRules.ValidateInterval(last.AddMinutes(15), last.AddHours(1), now));
    }
}
