using System.ComponentModel.DataAnnotations;

namespace Spotless.Api.Modules.Access;

/// <summary>Ustawienia modułu szlabanu – sekcja "Access" w appsettings.json.</summary>
public class AccessOptions
{
    public const string SectionName = "Access";

    /// <summary>RB-04: minimalna pewność odczytu tablicy (0–100), przy której LPR otwiera szlaban.</summary>
    [Range(1, 100)]
    public int PlateConfidenceThreshold { get; set; } = 90;

    /// <summary>Ile dni przechowujemy dziennik wjazdów (RODO).</summary>
    [Range(1, 365)]
    public int EventRetentionDays { get; set; } = 30;
}
