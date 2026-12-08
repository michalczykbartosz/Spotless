namespace Spotless.Api.Modules.Owners;

/// <summary>
/// Ustawienia właściciela (notatka 19.11). Wartości domyślne są w klasie,
/// można je nadpisać w appsettings, sekcja "Owners".
/// </summary>
public sealed class OwnersOptions
{
    public const string SectionName = "Owners";

    /// <summary>Najniższa kaucja (zł).</summary>
    public decimal MinDeposit { get; set; } = 50m;

    /// <summary>Najwyższa kaucja (zł).</summary>
    public decimal MaxDeposit { get; set; } = 200m;

    /// <summary>Dozwolone bufory między rezerwacjami (minuty).</summary>
    public int[] AllowedBufferMinutes { get; set; } = [15, 30, 45];
}
