using Microsoft.EntityFrameworkCore.ChangeTracking;

namespace FinBeat.Notify.Persistence.Interceptors;

using Domain.Models.Entities.Sms;

internal sealed partial class SmsTemplateHistoryInterceptor : TemplateHistoryInterceptorBase<SmsTemplateEntity>
{
    public static SmsTemplateHistoryInterceptor Instance { [MethodImpl(MethodImplOptions.AggressiveInlining)] get; } = new();

    protected override void ProcessChangeTracker(IEnumerable<EntityEntry<SmsTemplateEntity>> entries, DbContext context)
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
        [MapperIgnoreTarget(nameof(SmsTemplateHistoryEntity.Id))]
        [MapperIgnoreSource(nameof(SmsTemplateEntity.IsDeleted))]
        [MapProperty(nameof(SmsTemplateEntity.Id), nameof(SmsTemplateHistoryEntity.EntityId))]
        [MapValue(nameof(SmsTemplateHistoryEntity.HistoryCreatedAt), Use = nameof(CreatedAt))]
        public static partial SmsTemplateHistoryEntity ToHistoryEntity(SmsTemplateEntity entity, EntityState operation);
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
