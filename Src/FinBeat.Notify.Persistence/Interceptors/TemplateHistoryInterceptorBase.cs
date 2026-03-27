using Microsoft.EntityFrameworkCore.ChangeTracking;
using Microsoft.EntityFrameworkCore.Diagnostics;

namespace FinBeat.Notify.Persistence.Interceptors;

using Domain.Models.Entities.Base;

internal abstract class TemplateHistoryInterceptorBase<T> : SaveChangesInterceptor
    where T : TemplateEntityBase
{
    public override ValueTask<InterceptionResult<int>> SavingChangesAsync(
        DbContextEventData eventData,
        InterceptionResult<int> result,
        CancellationToken cancellationToken = default)
    {
        var context = eventData.Context;
        if (context == null) return base.SavingChangesAsync(eventData, result, cancellationToken);

        var entries = context.ChangeTracker.Entries<T>().ToArray();
        ProcessChangeTracker(entries, context);
        return base.SavingChangesAsync(eventData, result, cancellationToken);
    }

    public override InterceptionResult<int> SavingChanges(DbContextEventData eventData, InterceptionResult<int> result)
    {
        var context = eventData.Context;
        if (context == null) return base.SavingChanges(eventData, result);

        var entries = context.ChangeTracker.Entries<T>().ToArray();
        ProcessChangeTracker(entries, context);
        return base.SavingChanges(eventData, result);
    }

    protected abstract void ProcessChangeTracker(IEnumerable<EntityEntry<T>> entries, DbContext context);
}
