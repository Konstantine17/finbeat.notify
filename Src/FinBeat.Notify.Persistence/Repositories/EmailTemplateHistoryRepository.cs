using Utilities.Db.EntityFrameworkCore.NpgSql.Repositories;
using ZiggyCreatures.Caching.Fusion;

namespace FinBeat.Notify.Persistence.Repositories;

using Contexts;
using Domain.Database;
using Domain.Database.Repositories;
using Domain.Models.Entities.Email;

internal sealed partial class EmailTemplateHistoryRepository(NotifyContext ctx, IFusionCache cache)
    : RepositoryBase<long, EmailTemplateHistoryEntity>(ctx), IEmailTemplateHistoryRepository
{
    public async ValueTask<EmailTemplateHistoryEntity?> FindValueByTemplateIdAsync(string templateId,
        CancellationToken cancellationToken = default)
    {
        return await cache.GetOrSetAsync(
            $"{CacheTags.EmailTemplateHistoryKey}:{templateId}",
            async token => await ctx.Set<EmailTemplateHistoryEntity>()
                .AsNoTracking()
                .FirstOrDefaultAsync(x => x.TemplateId == templateId, token),
            TimeSpan.FromMinutes(10), cancellationToken
        );
    }

    public async ValueTask<IReadOnlyList<EmailTemplateHistoryEntity>> FindValueByEmailTemplateIdAsync(
        Guid emailTemplateId,
        CancellationToken cancellationToken = default)
    {
        return await ctx.Set<EmailTemplateHistoryEntity>()
            .AsNoTracking()
            .Where(x => x.EntityId == emailTemplateId)
            .ToListAsync(cancellationToken);
    }

    public async ValueTask<bool> RollbackAsync(long historyId, CancellationToken cancellationToken = default)
    {
        var history = await ctx.Set<EmailTemplateHistoryEntity>()
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == historyId, cancellationToken);
        if (history == null) return false;
        
        var template = await ctx.Set<EmailTemplateEntity>()
            .IgnoreQueryFilters()
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == history.EntityId, cancellationToken);
        if (template == null) return false;
        Mapper.ToEmailEntity(template, history);
        ctx.Update(template);
        await ctx.SaveChangesAsync(cancellationToken);

        return true;
    }

    [Mapper(RequiredMappingStrategy = RequiredMappingStrategy.None), ExcludeFromCodeCoverage]
    private static partial class Mapper
    {
        [MapValue(nameof(EmailTemplateEntity.IsDeleted), value: false)]
        [MapValue(nameof(EmailTemplateEntity.DeletedAt), value: null)]
        [MapValue(nameof(EmailTemplateEntity.UpdatedAt), Use = nameof(UpdatedAt))]
        [MapperIgnoreTarget(nameof(EmailTemplateEntity.Id))]
        public static partial void ToEmailEntity(
            [MappingTarget] EmailTemplateEntity target,
            EmailTemplateHistoryEntity history);

        private static DateTimeOffset UpdatedAt() => DateTimeOffset.UtcNow;
    }
}
