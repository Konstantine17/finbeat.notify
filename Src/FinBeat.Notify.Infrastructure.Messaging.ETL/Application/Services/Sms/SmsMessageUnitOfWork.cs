using System.Globalization;
using FinBeat.Notify.Domain.Database.Repositories;

namespace FinBeat.Notify.Infrastructure.Messaging.ETL.Application.Services.Sms;

using Domain.Database;
using Domain.Models.Entities.Sms;
using ETL.Domain.Services;
using Events;

public class SmsMessageUnitOfWork(
    IEventRepository eventRepository,
    ISmsTemplateRepository templateRepository,
    ISmsRepository smsRepository) : ISmsMessageUnitOfWork
{
    public async Task<SmsMessageEvent?[]> GetQueueAsync(int count = 100, long? channelId = null,
        CancellationToken cancellationToken = default)
    {
        var smsEntities = await smsRepository.GetQueueAsync(count, channelId, cancellationToken);
        var messages = new SmsMessageEvent?[smsEntities.Length];

        for (var index = 0; index < smsEntities.Length; index++)
        {
            var smsEntity = smsEntities[index];
            messages[index] = await CreateMessageAsync(smsEntity, cancellationToken);
        }

        return messages;
    }

    private async Task<SmsMessageEvent?> CreateMessageAsync(SmsEntity smsEntity,
        CancellationToken cancellationToken = default)
    {
        var msg = new SmsMessageEvent
        {
            Id = Ulid.NewUlid().ToGuid(),
            Reference = smsEntity.Id.ToString(),
            To = smsEntity.Recipient,
            Message = string.Empty,
            Variables = [],
            IsTemplate = false,
            Activity = null
        };

        if (smsEntity.TemplateId != null)
        {
            var template = await templateRepository.FindValueByTemplateIdAsync(smsEntity.TemplateId, cancellationToken);
            if (template == null)
            {
                await smsRepository.SetMessageStatusAsync(smsEntity.Id, NotifyStatus.Failed,
                    $"Template {smsEntity.TemplateId} not found", cancellationToken);
                return null;
            }

            msg.IsTemplate = true;
            msg.Message = template.Text;
            msg.Variables = await smsRepository.GetTemplateParameters(smsEntity.Id, cancellationToken);
        }
        else
        {
            if (smsEntity.Message == null)
            {
                await smsRepository.SetMessageStatusAsync(smsEntity.Id, NotifyStatus.Failed,
                    "Message body is empty",
                    cancellationToken);
                return null;
            }

            msg.Message = smsEntity.Message;
            msg.Variables = [];
        }

        var clientId = smsEntity.ClientId?.ToString(CultureInfo.InvariantCulture);
        if (clientId != null)
            msg.Variables.Add("etl:clientId", clientId);

        return msg;
    }

    public async Task AddEventIdAsync(SmsMessageEvent messageEvent, CancellationToken cancellationToken = default)
        => await eventRepository.AddEventIdAsync(long.Parse(messageEvent.Reference!),
            messageEvent.Id,
            MessageType.Sms,
            cancellationToken
        );

    public async Task SetMessageStatusAsync(Guid eventId, NotifyStatus status, string? statusMessage = null,
        CancellationToken cancellationToken = default)
    {
        var messageId = await eventRepository.FindMessageIdAsync(eventId, MessageType.Sms, cancellationToken);
        if (messageId == null)
        {
            throw new InvalidOperationException($"Message with event ID {eventId} not found.");
        }

        await smsRepository.SetMessageStatusAsync(messageId.Value, status, statusMessage, cancellationToken);
    }
    
    public async Task SetMessageStatusAsync(string reference, NotifyStatus status, string? statusMessage = null,
        CancellationToken cancellationToken = default)
    {
        if (!long.TryParse(reference, out var messageId))
        {
            throw new ArgumentException($"Invalid message reference: {reference}", nameof(reference));
        }

        await smsRepository.SetMessageStatusAsync(messageId, status, statusMessage, cancellationToken);
    }
}
