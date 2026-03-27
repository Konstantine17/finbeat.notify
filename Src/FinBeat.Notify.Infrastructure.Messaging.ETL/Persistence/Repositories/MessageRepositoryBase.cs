using Microsoft.EntityFrameworkCore;

namespace FinBeat.Notify.Infrastructure.Messaging.ETL.Persistence.Repositories;

using Contexts;
using Domain.Database;
using Domain.Models.Entities;
using Domain.Utilities;
using Events;

internal abstract class MessageRepositoryBase<TEntity, TTemplateParameter, TEntityStatus>(EtlContext ctx)
    : IMessageRepositoryBase<TEntity>
    where TEntity : class, IMessageEntity
    where TEntityStatus : class, IMessageEntityStatus, new()
    where TTemplateParameter : class, IMessageEntityTemplateParameter
{
    public Task<TEntity[]> GetQueueAsync(
        int count = 100,
        long? channelId = null,
        CancellationToken cancellationToken = default
    ) => ctx.Set<TEntity>()
        .AsNoTracking()
        .Where(x =>
            channelId.HasValue
                ? x.ChannelTypeId == channelId.Value && x.Status == NotifyStatus.New.GetNotifyStatusString()
                : x.Status == NotifyStatus.New.GetNotifyStatusString()
        )
        .OrderByDescending(x => x.Id)
        .ToArrayAsync(cancellationToken);

    public Task<Dictionary<string, string>> GetTemplateParameters(long messageId, CancellationToken cancellationToken = default)
        => ctx.Set<TTemplateParameter>()
            .Where(x => x.MessageId == messageId)
            .AsNoTracking()
            .ToDictionaryAsync(x => x.Variable, x => x.Value, cancellationToken);

    public async Task SetMessageStatusAsync(long messageId, NotifyStatus status, string? statusMessage = null,
        CancellationToken cancellationToken = default)
    {
        var messageEntity = await ctx.Set<TEntity>()
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == messageId, cancellationToken);

        if (messageEntity == null) return;
        var messageStatusEntities = ctx.Set<TEntityStatus>();
        var messageStatusEntity = new TEntityStatus
        {
            NotifyId = messageEntity.Id,
            Status = status.GetNotifyStatusString(),
            Dt = DateTime.UtcNow,
            StatusDesc = statusMessage,
        };

        messageEntity.StatusDt = DateTime.UtcNow;
        messageEntity.Status = status.GetNotifyStatusString();

        if (status == NotifyStatus.Sent)
            messageEntity.SendDt = DateTime.UtcNow;

        ctx.Set<TEntity>().Update(messageEntity);
        messageStatusEntities.Add(messageStatusEntity);
        await ctx.SaveChangesAsync(cancellationToken);
    }
}
