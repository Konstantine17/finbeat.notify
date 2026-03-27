using Utilities.Db.EntityFrameworkCore.NpgSql.Repositories;
using ZiggyCreatures.Caching.Fusion;

namespace FinBeat.Notify.Persistence.Repositories;

using Contexts;
using Domain.Database;
using Domain.Database.Repositories;
using Domain.Models.Entities.Push;

internal sealed partial class PushTemplateHistoryRepository(NotifyContext ctx, IFusionCache cache)
    : RepositoryBase<long, PushTemplateHistoryEntity>(ctx), IPushTemplateHistoryRepository
{
    public async ValueTask<PushTemplateHistoryEntity?> FindValueByTemplateIdAsync(string templateId,
        CancellationToken cancellationToken = default)
    {
        return await cache.GetOrSetAsync(
            $"{CacheTags.PushTemplateHistoryKey}:{templateId}",
            async token => await ctx.Set<PushTemplateHistoryEntity>()
                .AsNoTracking()
                .FirstOrDefaultAsync(x => x.TemplateId == templateId, token),
            TimeSpan.FromMinutes(10), cancellationToken
        );
    }

    public async ValueTask<IReadOnlyList<PushTemplateHistoryEntity>> FindValueByPushTemplateIdAsync(
        Guid pushTemplateId,
        CancellationToken cancellationToken = default)
    {
        return await ctx.Set<PushTemplateHistoryEntity>()
            .AsNoTracking()
            .Where(x => x.EntityId == pushTemplateId)
            .ToListAsync(cancellationToken);
    }

    public async ValueTask<bool> RollbackAsync(long historyId, CancellationToken cancellationToken = default)
    {
        var history = await ctx.Set<PushTemplateHistoryEntity>()
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == historyId, cancellationToken);
        if (history == null) return false;
        
        var template = await ctx.Set<PushTemplateEntity>()
            .AsNoTracking()
            .IgnoreQueryFilters()
            .FirstOrDefaultAsync(x => x.Id == history.EntityId, cancellationToken);
        if (template == null) return false;
        Mapper.ToPushEntity(template, history);
        ctx.Update(template);
        await ctx.SaveChangesAsync(cancellationToken);

        return true;
    }

    [Mapper(RequiredMappingStrategy = RequiredMappingStrategy.None), ExcludeFromCodeCoverage]
    private static partial class Mapper
    {
        [MapValue(nameof(PushTemplateEntity.IsDeleted), value: false)]
        [MapValue(nameof(PushTemplateEntity.DeletedAt), value: null)]
        [MapValue(nameof(PushTemplateEntity.UpdatedAt), Use = nameof(UpdatedAt))]
        [MapperIgnoreTarget(nameof(PushTemplateEntity.Id))]
        public static partial void ToPushEntity(
            [MappingTarget] PushTemplateEntity target,
            PushTemplateHistoryEntity history);

        private static DateTimeOffset UpdatedAt() => DateTimeOffset.UtcNow;
    }
}
