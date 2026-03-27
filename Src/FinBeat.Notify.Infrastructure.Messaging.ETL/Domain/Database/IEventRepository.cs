namespace FinBeat.Notify.Infrastructure.Messaging.ETL.Domain.Database;

using Events;

public interface IEventRepository
{
    Task AddEventIdAsync(long messageId, Guid eventId, MessageType type, CancellationToken cancellationToken = default);
    Task<long?> FindMessageIdAsync(Guid eventId, MessageType type, CancellationToken cancellationToken = default);
}
