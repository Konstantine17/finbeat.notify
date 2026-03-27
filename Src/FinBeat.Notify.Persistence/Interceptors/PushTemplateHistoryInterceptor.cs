using Microsoft.EntityFrameworkCore.ChangeTracking;

namespace FinBeat.Notify.Persistence.Interceptors;

using Domain.Models.Entities.Push;

internal sealed partial class PushTemplateHistoryInterceptor : TemplateHistoryInterceptorBase<PushTemplateEntity>
{
    public static PushTemplateHistoryInterceptor Instance { [MethodImpl(MethodImplOptions.AggressiveInlining)] get; } = new();

    protected override void ProcessChangeTracker(IEnumerable<EntityEntry<PushTemplateEntity>> entries, DbContext context)
    {
        foreach (var entry in entries)
        {
            if (entry.State is EntityState.Added or EntityState.Modified or EntityState.Deleted)
            {
                context.Add(Mapper.ToHistoryEntity(entry.Entity, entry.State));
            }
        }
    }

    [Mapper, ExcludeFromCodeCoverage]
    private static partial class Mapper
    {
        [MapperIgnoreTarget(nameof(PushTemplateHistoryEntity.Id))]
        [MapperIgnoreSource(nameof(PushTemplateEntity.IsDeleted))]
        [MapProperty(nameof(PushTemplateEntity.Id), nameof(PushTemplateHistoryEntity.EntityId))]
        [MapValue(nameof(PushTemplateHistoryEntity.HistoryCreatedAt), Use = nameof(CreatedAt))]
        public static partial PushTemplateHistoryEntity ToHistoryEntity(PushTemplateEntity entity, EntityState operation);
        private static DateTimeOffset CreatedAt() => DateTimeOffset.UtcNow;

        private static string Operation(EntityState operation) => operation switch
        {
            EntityState.Added => "CREATE",
            EntityState.Modified => "UPDATE",
            EntityState.Deleted => "DELETE",
            _ => "UNKNOWN"
        };
    }
}
