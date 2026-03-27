using Utilities.Db.EntityFrameworkCore.NpgSql.Repositories;
using ZiggyCreatures.Caching.Fusion;

namespace FinBeat.Notify.Persistence.Repositories;

using Contexts;
using Domain.Database;
using Domain.Database.Repositories;
using Domain.Models.Entities.Email;
using Domain.Models.Entities.Push;
using Domain.Models.Entities.Sms;

internal sealed class EmailTemplateTemplateRepository(NotifyContext ctx, IFusionCache cache)
    : RepositoryBase<Guid, EmailTemplateEntity>(ctx), IEmailTemplateRepository
{
    public async ValueTask<EmailTemplateEntity?> FindValueByTemplateIdAsync(string templateId,
        CancellationToken cancellationToken = default)
    {
        return await cache.GetOrSetAsync(
            $"{CacheTags.EmailTemplateKey}:{templateId}",
            async token => await ctx.Set<EmailTemplateEntity>()
                .AsNoTracking()
                .FirstOrDefaultAsync(x => x.TemplateId == templateId, token),
            TimeSpan.FromMinutes(10), cancellationToken
        );
    }
}

internal sealed class SmsTemplateRepository(NotifyContext ctx, IFusionCache cache)
    : RepositoryBase<Guid, SmsTemplateEntity>(ctx), ISmsTemplateRepository
{
    public ValueTask<SmsTemplateEntity?> FindValueByTemplateIdAsync(string templateId, CancellationToken cancellationToken = default)
    {
        return cache.GetOrSetAsync(
            $"{CacheTags.SmsTemplateKey}:{templateId}",
            async token => await ctx.Set<SmsTemplateEntity>()
                .AsNoTracking()
                .FirstOrDefaultAsync(x => x.TemplateId == templateId, token),
            TimeSpan.FromMinutes(10), cancellationToken
        );
    }
}

internal sealed class PushTemplateRepository(NotifyContext ctx, IFusionCache cache)
    : RepositoryBase<Guid, PushTemplateEntity>(ctx), IPushTemplateRepository
{
    public ValueTask<PushTemplateEntity?> FindValueByTemplateIdAsync(string templateId, CancellationToken cancellationToken = default)
    {
        return cache.GetOrSetAsync(
            $"{CacheTags.PushTemplateKey}:{templateId}",
            async token => await ctx.Set<PushTemplateEntity>()
                .AsNoTracking()
                .FirstOrDefaultAsync(x => x.TemplateId == templateId, token),
            TimeSpan.FromMinutes(10), cancellationToken
        );
    }
}
