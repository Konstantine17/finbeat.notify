namespace FinBeat.Notify.Infrastructure.Messaging.ETL.Domain.Services;

using Events;

public interface IEmailMessageUnitOfWork
{
    Task<IReadOnlyCollection<EmailMessageEvent?>> GetQueueAsync(int count = 100, long? channelId = null,
        CancellationToken cancellationToken = default);

    Task AddEventIdAsync(EmailMessageEvent messageEvent, CancellationToken cancellationToken = default);

    Task SetMessageStatusAsync(Guid eventId, NotifyStatus status, string? statusMessage,
        CancellationToken cancellationToken = default);

    Task SetMessageStatusAsync(Guid eventId, NotifyStatus status, CancellationToken cancellationToken = default)
        => SetMessageStatusAsync(eventId, status, null, cancellationToken);

    Task SetMessageFailedAsync(Guid eventId, string statusMessage,
        CancellationToken cancellationToken = default)
        => SetMessageStatusAsync(eventId, NotifyStatus.Failed, statusMessage, cancellationToken);

    Task SetMessageSentAsync(Guid eventId, CancellationToken cancellationToken = default)
        => SetMessageStatusAsync(eventId, NotifyStatus.Sent, cancellationToken);

    Task SetMessagePendingAsync(Guid eventId, CancellationToken cancellationToken = default)
        => SetMessageStatusAsync(eventId, NotifyStatus.Pending, cancellationToken);
    
    Task SetMessageStatusAsync(string reference, NotifyStatus status, string? statusMessage,
        CancellationToken cancellationToken = default);
    
    Task SetMessageStatusAsync(string reference, NotifyStatus status, CancellationToken cancellationToken = default)
        => SetMessageStatusAsync(reference, status, null, cancellationToken);
    
    Task SetMessageFailedAsync(string reference, string statusMessage, CancellationToken cancellationToken = default)
        => SetMessageStatusAsync(reference, NotifyStatus.Failed, statusMessage, cancellationToken);

    Task SetMessageSentAsync(string reference, CancellationToken cancellationToken = default)
        => SetMessageStatusAsync(reference, NotifyStatus.Sent, cancellationToken);
    
    Task SetMessagePendingAsync(string reference, CancellationToken cancellationToken = default)
        => SetMessageStatusAsync(reference, NotifyStatus.Pending, cancellationToken);
}
