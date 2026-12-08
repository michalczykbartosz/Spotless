namespace Spotless.Api.Modules.Companies;

public class CompanyOptions
{
    public const string SectionName = "Companies";

    /// <summary>Ile dni do przodu automatycznie generować okna dostępności (domyślnie 30).</summary>
    public int HorizonDays { get; set; } = 30;

    /// <summary>Domyślny bufor bezpieczeństwa przed startem pracy biura (minuty).</summary>
    public int DefaultPreWorkBufferMinutes { get; set; } = 60;

    /// <summary>Domyślny bufor po zakończeniu pracy biura (minuty).</summary>
    public int DefaultPostWorkBufferMinutes { get; set; } = 15;

    /// <summary>Strefa czasowa biura (domyślnie Polska).</summary>
    public string TimeZoneId { get; set; } = "Europe/Warsaw";
}
