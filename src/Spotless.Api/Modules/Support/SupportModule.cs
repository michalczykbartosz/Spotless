namespace Spotless.Api.Modules.Support;

/// <summary>
/// Moduł Osoby 5 (Mateusz): „miejsce zajęte” → automatyczne miejsce zastępcze bez kontaktu z obsługą.
/// Rejestracja w Program.cs: builder.Services.AddSupportModule(builder.Configuration);
/// </summary>
public static class SupportModule
{
    public static IServiceCollection AddSupportModule(this IServiceCollection services, IConfiguration config)
    {
        services.Configure<SupportOptions>(config.GetSection("Support"));
        services.AddHttpContextAccessor();
        services.AddScoped<CurrentUser>();
        services.AddScoped<ReplacementFinder>();
        services.AddScoped<IncidentService>();
        services.AddSingleton<PhotoStore>();
        return services;
    }
}

/// <summary>Reguły z analizy – wartości można nadpisać w appsettings, sekcja "Support".</summary>
public sealed class SupportOptions
{
    /// <summary>RB-02: miejsce zastępcze najwyżej tyle metrów (linia prosta) od zajętego.</summary>
    public double ReplacementRadiusM { get; set; } = 500;
    /// <summary>RB-03: maksymalnie tyle propozycji.</summary>
    public int MaxProposals { get; set; } = 3;
    /// <summary>RB-01: telefon najwyżej tyle metrów od zarezerwowanego miejsca.</summary>
    public double MaxReporterDistanceM { get; set; } = 100;
    /// <summary>RB-01: gorsza dokładność GPS → zgłoszenie trafia do konsultanta.</summary>
    public double MaxGpsAccuracyM { get; set; } = 50;
    /// <summary>RB-01: zgłoszenie możliwe od tylu minut przed początkiem rezerwacji.</summary>
    public int ReportBeforeStartMin { get; set; } = 15;
    /// <summary>RB-05: tyle zgłoszeń automat obsłuży jednemu kierowcy w 30 dni.</summary>
    public int AutoLimitPer30Days { get; set; } = 2;
    public int MaxPhotoMb { get; set; } = 10;
    /// <summary>Folder na zdjęcia (lokalnie). Później: magazyn plików w chmurze.</summary>
    public string PhotoFolder { get; set; } = "uploads";
    /// <summary>Tylko do testów z domu: pomija sprawdzanie godzin rezerwacji.</summary>
    public bool SkipTimeCheck { get; set; }
}

/// <summary>Błąd biznesowy z kodem HTTP i komunikatem dla użytkownika.</summary>
public sealed class SupportException(int status, string message) : Exception(message)
{
    public int Status { get; } = status;
}
