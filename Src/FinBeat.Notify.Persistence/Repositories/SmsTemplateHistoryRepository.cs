using Utilities.Db.EntityFrameworkCore.NpgSql.Repositories;
using ZiggyCreatures.Caching.Fusion;

namespace FinBeat.Notify.Persistence.Repositories;

using Contexts;
using Domain.Database;
using Domain.Database.Repositories;
using Domain.Models.Entities.Sms;

internal sealed partial class SmsTemplateHistoryRepository(NotifyContext ctx, IFusionCache cache)
    : RepositoryBase<long, SmsTemplateHistoryEntity>(ctx), ISmsTemplateHistoryRepository
{
    public async ValueTask<SmsTemplateHistoryEntity?> FindValueByTemplateIdAsync(string templateId,
        CancellationToken cancellationToken = default)
    {
        return await cache.GetOrSetAsync(
            $"{CacheTags.SmsTemplateHistoryKey}:{templateId}",
            async token => await ctx.Set<SmsTemplateHistoryEntity>()
                .AsNoTracking()
                .FirstOrDefaultAsync(x => x.TemplateId == templateId, token),
            TimeSpan.FromMinutes(10), cancellationToken
        );
    }

    public async ValueTask<IReadOnlyList<SmsTemplateHistoryEntity>> FindValueBySmsTemplateIdAsync(
        Guid smsTemplateId,
        CancellationToken cancellationToken = default)
    {
        return await ctx.Set<SmsTemplateHistoryEntity>()
            .Where(x => x.EntityId == smsTemplateId)
            .AsNoTracking()
            .ToListAsync(cancellationToken);
    }

    public async ValueTask<bool> RollbackAsync(long historyId, CancellationToken cancellationToken = default)
    {
        var history = await ctx.Set<SmsTemplateHistoryEntity>()
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == historyId, cancellationToken);
        if (history == null) return false;
        
        var template = await ctx.Set<SmsTemplateEntity>()
            .AsNoTracking()
            .IgnoreQueryFilters()
            .FirstOrDefaultAsync(x => x.Id == history.EntityId, cancellationToken);
        if (template == null) return false;
        Mapper.ToSmsEntity(template, history);
        ctx.Update(template);
        await ctx.SaveChangesAsync(cancellationToken);

        return true;
    }

    [Mapper(RequiredMappingStrategy = RequiredMappingStrategy.None), ExcludeFromCodeCoverage]
    private static partial class Mapper
    {
        [MapValue(nameof(SmsTemplateEntity.IsDeleted), value: false)]
        [MapValue(nameof(SmsTemplateEntity.DeletedAt), value: null)]
        [MapValue(nameof(SmsTemplateEntity.UpdatedAt), Use = nameof(UpdatedAt))]
        [MapperIgnoreTarget(nameof(SmsTemplateEntity.Id))]
        public static partial void ToSmsEntity(
            [MappingTarget] SmsTemplateEntity target,
            SmsTemplateHistoryEntity history);

        private static DateTimeOffset UpdatedAt() => DateTimeOffset.UtcNow;
    }
}
