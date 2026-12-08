using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Spotless.Api.Data.Entities;

namespace Spotless.Api.Modules.Access;

/// <summary>
/// Dziennik wjazdów jest tylko do dopisywania – wpisów nie wolno edytować ani usuwać
/// (są dowodem przy reklamacjach). Wyjątek: usuwanie po okresie przechowywania,
/// które idzie przez ExecuteDelete i omija change tracker.
/// </summary>
public class EntryEventAppendOnlyInterceptor : SaveChangesInterceptor
{
    public override InterceptionResult<int> SavingChanges(DbContextEventData eventData, InterceptionResult<int> result)
    {
        EnsureAppendOnly(eventData.Context);
        return base.SavingChanges(eventData, result);
    }

    public override ValueTask<InterceptionResult<int>> SavingChangesAsync(
        DbContextEventData eventData, InterceptionResult<int> result, CancellationToken cancellationToken = default)
    {
        EnsureAppendOnly(eventData.Context);
        return base.SavingChangesAsync(eventData, result, cancellationToken);
    }

    private static void EnsureAppendOnly(DbContext? context)
    {
        if (context is null)
            return;

        var changed = context.ChangeTracker.Entries<EntryEvent>()
            .Any(e => e.State is EntityState.Modified or EntityState.Deleted);

        if (changed)
            throw new InvalidOperationException("Dziennik wjazdów jest tylko do dopisywania – nie można edytować ani usuwać wpisów.");
    }
}
