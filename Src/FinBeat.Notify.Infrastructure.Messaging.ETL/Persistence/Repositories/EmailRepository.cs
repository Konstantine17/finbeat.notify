using Microsoft.EntityFrameworkCore;

namespace FinBeat.Notify.Infrastructure.Messaging.ETL.Persistence.Repositories;

using Contexts;
using Domain.Database;
using Domain.Models.Entities.Email;

internal sealed class EmailRepository(EtlContext ctx)
    : MessageRepositoryBase<EmailEntity, EmailTemplateParametersEntity, EmailStatusEntity>(ctx),
        IEmailRepository
{
    private readonly EtlContext _ctx = ctx;

    public async Task<Dictionary<string, string>> GetAttachmentsAsync(long messageId,
        CancellationToken cancellationToken = default)
        => await _ctx.Set<EmailAttachEntity>()
            .Where(x => x.NotifyId == messageId)
            .AsNoTracking()
            .ToDictionaryAsync(x => x.AttachFileName, x => Convert.ToBase64String(x.AttachFileContent), cancellationToken);
}
