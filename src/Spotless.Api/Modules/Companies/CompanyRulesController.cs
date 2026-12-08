using Microsoft.AspNetCore.Mvc;

namespace Spotless.Api.Modules.Companies;

[ApiController]
[Route("api/companies/{companyId:guid}/off-hours-rule")]
public class CompanyRulesController(OffHoursRuleService ruleService) : ControllerBase
{
    /// <summary>Konfiguruje automatyczną regułę udostępniania miejsc firmowych poza godzinami pracy.</summary>
    [HttpPost]
    public async Task<ActionResult<OffHoursRuleResponse>> ConfigureRule(
        Guid companyId,
        [FromBody] ConfigureOffHoursRuleRequest request,
        [FromHeader(Name = "X-User-Id")] Guid? userId,
        CancellationToken ct)
    {
        try
        {
            var result = await ruleService.ConfigureRuleAsync(companyId, request, ct);
            return Ok(result);
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { error = ex.Message });
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { error = ex.Message });
        }
        catch (InvalidOperationException ex)
        {
            return UnprocessableEntity(new { error = ex.Message });
        }
    }

    /// <summary>Pobiera podsumowanie aktywnej reguły i wygenerowanych okien poza godzinami pracy.</summary>
    [HttpGet]
    public async Task<ActionResult<ActiveWindowsSummaryResponse>> GetActiveRule(
        Guid companyId,
        [FromHeader(Name = "X-User-Id")] Guid? userId,
        CancellationToken ct)
    {
        try
        {
            var result = await ruleService.GetActiveRuleSummaryAsync(companyId, ct);
            return Ok(result);
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { error = ex.Message });
        }
    }

    /// <summary>Wyłącza regułę i usuwa przyszłe okna dostępności wygenerowane automatycznie.</summary>
    [HttpDelete]
    public async Task<IActionResult> DisableRule(
        Guid companyId,
        [FromHeader(Name = "X-User-Id")] Guid? userId,
        CancellationToken ct)
    {
        var removedCount = await ruleService.DisableRuleAsync(companyId, ct);
        return Ok(new { removedFutureWindows = removedCount });
    }
}
