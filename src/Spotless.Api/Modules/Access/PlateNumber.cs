namespace Spotless.Api.Modules.Access;

/// <summary>
/// Operacje na numerach rejestracyjnych. Tablice zawsze porównujemy w postaci
/// znormalizowanej – szlaban otwiera się tylko przy identycznej tablicy.
/// </summary>
public static class PlateNumber
{
    /// <summary>Zostawia tylko litery i cyfry, wielkimi literami: "we 4k721" → "WE4K721".</summary>
    public static string Normalize(string? plate)
    {
        if (string.IsNullOrWhiteSpace(plate))
            return string.Empty;

        return new string(plate
            .Where(char.IsLetterOrDigit)
            .Select(char.ToUpperInvariant)
            .ToArray());
    }

    /// <summary>Polska tablica: 4–8 znaków A–Z i 0–9, zaczyna się od litery.</summary>
    public static bool IsValid(string? plate)
    {
        var normalized = Normalize(plate);
        return normalized.Length is >= 4 and <= 8
               && normalized[0] is >= 'A' and <= 'Z'
               && normalized.All(c => c is >= 'A' and <= 'Z' or >= '0' and <= '9');
    }
}
