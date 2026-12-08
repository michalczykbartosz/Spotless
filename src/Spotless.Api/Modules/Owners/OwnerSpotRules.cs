namespace Spotless.Api.Modules.Owners;

/// <summary>
/// Walidacja ustawień miejsca po stronie serwera (notatka 19.11).
/// Czyste funkcje bez bazy – testowane w OwnerSpotRulesTests.
/// Wynik: pole → komunikaty; pusty słownik = poprawne dane.
/// </summary>
public static class OwnerSpotRules
{
    public const int MaxNameLength = 200;
    public const int MaxAddressLength = 300;
    public const int MaxNumberLength = 20;
    public const int MaxFloorLength = 20;
    public const int MaxInstructionsLength = 1000;

    public static Dictionary<string, string[]> Validate(CreateSpotRequest r, OwnersOptions o)
    {
        var errors = new Dictionary<string, List<string>>();

        Required(errors, nameof(r.ParkingName), r.ParkingName, MaxNameLength, "Podaj nazwę parkingu.");
        Required(errors, nameof(r.Address), r.Address, MaxAddressLength, "Podaj adres.");

        if (r.Longitude is not { } lng || double.IsNaN(lng) || lng is < -180 or > 180)
            Add(errors, nameof(r.Longitude), "Długość geograficzna musi być w zakresie -180…180.");
        if (r.Latitude is not { } lat || double.IsNaN(lat) || lat is < -90 or > 90)
            Add(errors, nameof(r.Latitude), "Szerokość geograficzna musi być w zakresie -90…90.");

        ValidateSpot(errors, r.Number, r.Floor, r.HourlyRate, r.Deposit, r.BufferMinutes,
            r.AccessInstructions, r.Type, r.MaxHeightCm, o);

        return Freeze(errors);
    }

    public static Dictionary<string, string[]> Validate(UpdateSpotRequest r, OwnersOptions o)
    {
        var errors = new Dictionary<string, List<string>>();
        ValidateSpot(errors, r.Number, r.Floor, r.HourlyRate, r.Deposit, r.BufferMinutes,
            r.AccessInstructions, r.Type, r.MaxHeightCm, o);
        return Freeze(errors);
    }

    public static bool IsValidHourlyRate(decimal rate) => rate > 0;

    public static bool IsValidDeposit(decimal deposit, OwnersOptions o) =>
        deposit >= o.MinDeposit && deposit <= o.MaxDeposit;

    public static bool IsValidBuffer(int minutes, OwnersOptions o) => o.AllowedBufferMinutes.Contains(minutes);

    private static void ValidateSpot(Dictionary<string, List<string>> errors, string number, string? floor,
        decimal hourlyRate, decimal deposit, int bufferMinutes, string? instructions,
        Data.Entities.SpotType type, int? maxHeightCm, OwnersOptions o)
    {
        Required(errors, "Number", number, MaxNumberLength, "Podaj numer miejsca.");
        Optional(errors, "Floor", floor, MaxFloorLength);
        Optional(errors, "AccessInstructions", instructions, MaxInstructionsLength);

        if (!IsValidHourlyRate(hourlyRate))
            Add(errors, "HourlyRate", "Stawka godzinowa musi być większa od 0.");
        if (!IsValidDeposit(deposit, o))
            Add(errors, "Deposit", $"Kaucja musi wynosić od {o.MinDeposit} do {o.MaxDeposit} zł.");
        if (!IsValidBuffer(bufferMinutes, o))
            Add(errors, "BufferMinutes", $"Bufor musi wynosić {string.Join(", ", o.AllowedBufferMinutes)} min.");
        if (!Enum.IsDefined(type))
            Add(errors, "Type", "Nieznany typ miejsca.");
        if (maxHeightCm is <= 0)
            Add(errors, "MaxHeightCm", "Maksymalna wysokość musi być większa od 0.");
    }

    private static void Required(Dictionary<string, List<string>> errors, string field, string? value, int maxLength, string message)
    {
        if (string.IsNullOrWhiteSpace(value)) Add(errors, field, message);
        else Optional(errors, field, value, maxLength);
    }

    private static void Optional(Dictionary<string, List<string>> errors, string field, string? value, int maxLength)
    {
        if (value is not null && value.Trim().Length > maxLength)
            Add(errors, field, $"Maksymalnie {maxLength} znaków.");
    }

    private static void Add(Dictionary<string, List<string>> errors, string field, string message)
    {
        if (!errors.TryGetValue(field, out var list)) errors[field] = list = [];
        list.Add(message);
    }

    private static Dictionary<string, string[]> Freeze(Dictionary<string, List<string>> errors) =>
        errors.ToDictionary(e => e.Key, e => e.Value.ToArray());
}
