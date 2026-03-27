using System.Diagnostics;
using System.Diagnostics.Metrics;
using FinBeat.Notify.Domain.Database.Repositories;
using FinBeat.Notify.Domain.Utilities;
using FinBeat.Notify.Events;
using FinBeat.Notify.Infrastructure.Messaging.ETL.Domain.Services;
using Utilities.Diagnostics;
using Wolverine.Attributes;

namespace FinBeat.Notify.Infrastructure.Messaging.ETL.Presentation.EventHandlers;

public sealed partial class NotifyStatusEventHandler : IDisposable
{
    private readonly ActivitySource _activitySource;
    private readonly ILogger<NotifyStatusEventHandler> _logger;
    private readonly IMessageStatusRepository _statusRepository;
    private readonly Meter _meter;
    private readonly Counter<long> _statusEventCounter;
    private readonly IEmailMessageUnitOfWork _emailService;
    private readonly ISmsMessageUnitOfWork _smsService;
    //private readonly IPushMessageUnitOfWork _pushService;

    public NotifyStatusEventHandler(ILogger<NotifyStatusEventHandler> logger,
        IActivitySourceFactory activitySourceFactory,
        IMessageStatusRepository statusRepository,
        IEmailMessageUnitOfWork emailService,
        ISmsMessageUnitOfWork smsService,
        //IPushMessageUnitOfWork pushService,
        IMeterFactory meterFactory)
    {
        _logger = logger;
        _statusRepository = statusRepository;
        _activitySource = activitySourceFactory.Create(PresentationLayer.Name);
        _meter = meterFactory.Create(PresentationLayer.Name);
        _statusEventCounter = _meter.CreateCounter<long>("notify_status_event_received_total", "The total number of NotifyStatusEvent messages received");
        _emailService = emailService;
        _smsService = smsService;
        //_pushService = pushService;
    }

    public async Task Handle(NotifyStatusEvent message, CancellationToken cancellationToken = default)
    {
        using var activity = _activitySource.StartActivity(nameof(NotifyStatusEventHandler));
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

        if (lastStatus.ClientId is not null || lastStatus.Reference == null)
        {
            return;
        }

        // Update status in remote database
        var messageType = lastStatus.MessageType.MessageTypeFromString();
        switch (messageType)
        {
            case MessageType.Email:
                await _emailService.SetMessageStatusAsync(lastStatus.Reference, message.Status, message.ErrorMessage, cancellationToken);
                break;
            case MessageType.Sms:
                await _smsService.SetMessageStatusAsync(lastStatus.Reference, message.Status, message.ErrorMessage, cancellationToken);
                break;
            case MessageType.PushNotification:
                //await _pushService.SetMessageStatusAsync(lastStatus.Reference, message.Status, message.ErrorMessage, cancellationToken);
                break;
            default:
                throw new ArgumentOutOfRangeException();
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
        //_meter.Dispose();
    }
}
