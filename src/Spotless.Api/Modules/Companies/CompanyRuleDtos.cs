namespace Spotless.Api.Modules.Companies;

public record ConfigureOffHoursRuleRequest(
    TimeOnly WorkDayStart,              // np. "08:00:00"
    TimeOnly WorkDayEnd,                // np. "16:00:00"
    List<DayOfWeek> WorkDays,           // np. ["Monday", "Tuesday", "Wednesday", "Thursday", "Friday"]
    bool AllowFullWeekends,             // true = Sob-Nd dostępne całą dobę (z zachowaniem bufora w poniedziałek rano)
    decimal HourlyRate,                 // np. 8.50 (PLN/h)
    int? PreWorkBufferMinutes = null,   // bufor przed startem pracy biura (domyślnie z CompanyOptions)
    int? PostWorkBufferMinutes = null,  // bufor po zakończeniu pracy biura
    List<Guid>? SpotIds = null          // null = wszystkie aktywne miejsca w parkingach firmy
);

public record OffHoursRuleResponse(
    Guid CompanyId,
    string CompanyName,
    TimeOnly WorkDayStart,
    TimeOnly WorkDayEnd,
    List<DayOfWeek> WorkDays,
    bool AllowFullWeekends,
    decimal HourlyRate,
    int PreWorkBufferMinutes,
    int PostWorkBufferMinutes,
    int AffectedSpotsCount,
    int GeneratedWindowsCount,
    DateTimeOffset GeneratedUntilUtc
);

public record ActiveWindowsSummaryResponse(
    Guid CompanyId,
    int TotalActiveSpots,
    int TotalFutureWindows,
    string? CurrentRecurrenceRule,
    decimal CurrentHourlyRate,
    List<WindowSampleDto> UpcomingWindowsPreview
);

public record WindowSampleDto(
    Guid SpotId,
    string SpotNumber,
    DateTimeOffset From,
    DateTimeOffset To
);
