using System.Diagnostics.Metrics;
using Wolverine.Attributes;

namespace FinBeat.Notify.Presentation.Api.EventHandlers;

using Domain.Database.Repositories;
using Domain.Models.Entities;
using Domain.Services;
using Events;

public sealed partial class NotifyStatusEventHandler : IDisposable
{
    private readonly ActivitySource _activitySource;
    private readonly ILogger<NotifyStatusEventHandler> _logger;
    private readonly IMessageStatusRepository _statusRepository;
    private readonly IWebhookService _webhookService;
    private readonly Meter _meter;
    private readonly Counter<long> _statusEventCounter;

    public NotifyStatusEventHandler(ILogger<NotifyStatusEventHandler> logger,
        IActivitySourceFactory activitySourceFactory,
        IMessageStatusRepository statusRepository,
        IWebhookService webhookService,
        IMeterFactory meterFactory)
    {
        _logger = logger;
        _statusRepository = statusRepository;
        _webhookService = webhookService;
        _activitySource = activitySourceFactory.Create(PresentationLayer.Name);
        _meter = meterFactory.Create(PresentationLayer.Name);
        _statusEventCounter = _meter.CreateCounter<long>("notify_status_event_received_total", "The total number of NotifyStatusEvent messages received");
    }

    [Transactional]
    public async Task Handle(NotifyStatusEvent message, CancellationToken cancellationToken = default)
    {
        using var activity = _activitySource.StartActivity(nameof(NotifyStatusEventHandler));
        activity?.SetTag("message.id", message.Id);
        activity?.SetTag("message.status", message.Status.ToString());

        var lastStatus = await _statusRepository.FindByMessageIdAsync(message.Id, cancellationToken);

        if (lastStatus == null)
        {
            activity?.SetStatus(ActivityStatusCode.Error, "Message not found in database");
            return;
        }
        
        // status priority check
        if (lastStatus.Status >= message.Status && message.Status > 0)
        {
            activity?.SetStatus(ActivityStatusCode.Ok, "Status not updated due to priority");
            return;
        }

        // Save the status update to the database
        await _statusRepository.InsertValueAsync(new MessageStatusEntity
        {
            MessageId = message.Id,
            Status = message.Status,
            ErrorMessage = message.ErrorMessage,
            ClientId = lastStatus.ClientId,
            Reference = lastStatus.Reference,
            ExternalClientId = lastStatus.ExternalClientId,
            MessageType = lastStatus.MessageType,
            CreatedAt = DateTimeOffset.UtcNow
        }, cancellationToken);
        var clientId = lastStatus.ClientId;
        if (clientId is not null)
        {
            activity?.SetTag("client.id", clientId.Value);
            await _webhookService.SendCallbackAsync(clientId.Value,
                new NotifyResult(message.Id, message.Status, lastStatus.Reference, lastStatus.ExternalClientId, message.ErrorMessage),
                cancellationToken);
        }

        _statusEventCounter.Add(1);
        Logger.ReceivedNotifyStatusEvent(_logger, message.Id);
        activity?.SetStatus(ActivityStatusCode.Ok);
    }

    [ExcludeFromCodeCoverage]
    private static partial class Logger
    {
        [LoggerMessage(0, LogLevel.Information, "Received NotifyStatusEvent with Id: {Id}")]
        public static partial void ReceivedNotifyStatusEvent(ILogger logger, Guid id);
    }

    public void Dispose()
    {
        _meter.Dispose();
    }
}
