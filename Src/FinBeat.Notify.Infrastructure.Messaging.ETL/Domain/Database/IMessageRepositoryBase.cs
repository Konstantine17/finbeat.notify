namespace FinBeat.Notify.Infrastructure.Messaging.ETL.Domain.Database;

using Events;

public interface IMessageRepositoryBase<TEntity>
    where TEntity : class
{
    Task<TEntity[]> GetQueueAsync(int count = 100,
        long? channelId = null,
        CancellationToken cancellationToken = default);

    Task<Dictionary<string, string>> GetTemplateParameters(long messageId,
        CancellationToken cancellationToken = default);

    Task SetMessageStatusAsync(long messageId, NotifyStatus status, string? statusMessage = null,
        CancellationToken cancellationToken = default);
}
