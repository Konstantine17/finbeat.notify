using Microsoft.EntityFrameworkCore.ChangeTracking;

namespace FinBeat.Notify.Persistence.Interceptors;

using Domain.Models.Entities.Email;

internal sealed partial class EmailTemplateHistoryInterceptor : TemplateHistoryInterceptorBase<EmailTemplateEntity>
{
    public static EmailTemplateHistoryInterceptor Instance { [MethodImpl(MethodImplOptions.AggressiveInlining)] get; } = new();

    protected override void ProcessChangeTracker(IEnumerable<EntityEntry<EmailTemplateEntity>> entries, DbContext context)
    {
        foreach (var entry in entries.ToArray())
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
        [MapperIgnoreTarget(nameof(EmailTemplateHistoryEntity.Id))]
        [MapperIgnoreSource(nameof(EmailTemplateEntity.IsDeleted))]
        [MapProperty(nameof(EmailTemplateEntity.Id), nameof(EmailTemplateHistoryEntity.EntityId))]
        [MapValue(nameof(EmailTemplateHistoryEntity.HistoryCreatedAt), Use = nameof(CreatedAt))]
        public static partial EmailTemplateHistoryEntity ToHistoryEntity(EmailTemplateEntity entity, EntityState operation);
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
