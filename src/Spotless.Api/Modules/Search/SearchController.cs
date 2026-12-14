using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Spotless.Api.Data.Entities;

namespace Spotless.Api.Modules.Search;

public sealed class SearchQuery
{
    /// <summary>Cel: szerokość geograficzna, np. 51.7618.</summary>
    [BindRequired, Range(-90, 90)] public double Lat { get; set; }
    /// <summary>Cel: długość geograficzna, np. 19.4578.</summary>
    [BindRequired, Range(-180, 180)] public double Lng { get; set; }
    /// <summary>Początek, pełny kwadrans, np. 2026-12-11T17:00:00+01:00. Puste = najbliższy kwadrans.</summary>
    public DateTimeOffset? From { get; set; }
    /// <summary>Koniec. Puste = początek + 2 h.</summary>
    public DateTimeOffset? To { get; set; }
    /// <summary>Promień w metrach. Domyślnie 1000; gdy brak wyników, aplikacja może zapytać o 2000.</summary>
    [Range(100, 2000)] public int RadiusM { get; set; } = SearchRules.DefaultRadiusM;
    /// <summary>Filtr: EvCharging, Disabled, Garage (zadaszone) albo Standard.</summary>
    public SpotType? Type { get; set; }
    /// <summary>Filtr: wysokość auta w cm – pomija miejsca z niższym ograniczeniem.</summary>
    [Range(1, 1000)] public int? VehicleHeightCm { get; set; }
}

/// <summary>Osoba 1 (Wiktor): wyszukiwanie wolnych miejsc.</summary>
[ApiController]
[Route("api/search")]
public sealed class SearchController(SpotSearch search) : ControllerBase
{
    /// <summary>WF-01: wolne miejsca w pobliżu celu na wybrane godziny, z czasem dojścia i ceną łączną.</summary>
    [HttpGet]
    public async Task<IActionResult> Search([FromQuery] SearchQuery q, CancellationToken ct)
    {
        var from = q.From ?? SearchRules.NextQuarter(DateTimeOffset.UtcNow);
        var to = q.To ?? from + SearchRules.DefaultDuration;
        var error = SearchRules.ValidateInterval(from, to, DateTimeOffset.UtcNow);
        if (error is not null) return BadRequest(new { message = error });

        var results = await search.SearchAsync(q, from, to, ct);
        return Ok(new { from, to, q.RadiusM, results });
    }
}
