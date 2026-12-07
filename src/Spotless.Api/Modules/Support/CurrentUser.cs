using System.Security.Claims;
using Microsoft.EntityFrameworkCore;
using Spotless.Api.Data;
using Spotless.Api.Data.Entities;

namespace Spotless.Api.Modules.Support;

/// <summary>
/// Kto wysyła żądanie. Gdy będzie logowanie (token), id weźmie się z tokenu ("sub").
/// TYMCZASOWO, tylko w trybie Development: id z nagłówka X-User-Id (do testów w Swaggerze).
/// </summary>
public sealed class CurrentUser(IHttpContextAccessor http, IWebHostEnvironment env, SpotlessDbContext db)
{
    public Guid Id
    {
        get
        {
            var ctx = http.HttpContext ?? throw new SupportException(401, "Brak kontekstu żądania.");
            var sub = ctx.User.FindFirst("sub")?.Value ?? ctx.User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (Guid.TryParse(sub, out var id)) return id;

            if (env.IsDevelopment() && Guid.TryParse(ctx.Request.Headers["X-User-Id"].ToString(), out var devId))
                return devId;

            throw new SupportException(401, "Zaloguj się. (Tryb dev: podaj nagłówek X-User-Id.)");
        }
    }

    /// <summary>Konsultant albo admin – widzi wszystkie zgłoszenia i może rozwiązywać ręcznie.</summary>
    public async Task<bool> IsStaffAsync(CancellationToken ct = default)
    {
        var id = Id;
        var role = await db.Users.Where(u => u.Id == id).Select(u => (UserRole?)u.Role).FirstOrDefaultAsync(ct);
        return role is UserRole.Consultant or UserRole.Admin;
    }
}
