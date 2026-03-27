using System.Globalization;
using FinBeat.Notify.Domain.Database.Repositories;

namespace FinBeat.Notify.Infrastructure.Messaging.ETL.Application.Services.Email;

using Domain.Database;
using Domain.Models.Entities.Email;
using Domain.Services;
using Events;

internal sealed class EmailMessageUnitOfWork(
    IEmailRepository emailRepository,
    IEmailTemplateRepository templateRepository,
    IEventRepository eventRepository
    )
    : IEmailMessageUnitOfWork
{
    private static readonly char[] BccSeparators = [',', ' ', ';'];

    public async Task<IReadOnlyCollection<EmailMessageEvent?>> GetQueueAsync(int count = 100, long? channelId = null,
        CancellationToken cancellationToken = default)
    {
        var emailEntities = await emailRepository.GetQueueAsync(count, channelId, cancellationToken);
        var messages = new EmailMessageEvent?[emailEntities.Length];

        for (var index = 0; index < emailEntities.Length; index++)
        {
            var emailEntity = emailEntities[index];
            messages[index] = await CreateMessageAsync(emailEntity, cancellationToken);
        }

        return messages;
    }

    private async Task<EmailMessageEvent?> CreateMessageAsync(EmailEntity emailEntity,
        CancellationToken cancellationToken = default)
    {
        var msg = new EmailMessageEvent
        {
            Id = Ulid.NewUlid().ToGuid(),
            Reference = emailEntity.Id.ToString(),
            Subject = emailEntity.Subject,
            From = emailEntity.Sender,
            To = emailEntity.Recipient,
            Bcc = emailEntity.Bcc?
                .Split(BccSeparators, StringSplitOptions.RemoveEmptyEntries)
                .ToList() ?? [],
            Message = string.Empty,
            Variables = [],
            ContentType = ContentType.PlainText,
            IsTemplate = false,
            Activity = null
        };

        if (emailEntity.FlgWithAttach == true)
            msg.Attachments = (await emailRepository.GetAttachmentsAsync(emailEntity.Id, cancellationToken));

        if (emailEntity.TemplateId != null)
        {
            var template = await templateRepository.FindValueByTemplateIdAsync(
                emailEntity.TemplateId,
                cancellationToken
            );
            if (template == null)
            {
                await emailRepository.SetMessageStatusAsync(emailEntity.Id, NotifyStatus.Failed,
                    $"Template {emailEntity.TemplateId} not found", cancellationToken);
                return null;
            }

            msg.IsTemplate = true;
            msg.ContentType = template.IsHtml ? ContentType.Html : ContentType.PlainText;
            msg.Message = template.Text;
            msg.Variables = await emailRepository.GetTemplateParameters(emailEntity.Id, cancellationToken);
        }
        else
        {
            if (emailEntity.Message == null)
            {
                await emailRepository.SetMessageStatusAsync(emailEntity.Id, NotifyStatus.Failed,
                    "Message body is empty",
                    cancellationToken);
                return null;
            }

            msg.ContentType = emailEntity.IsHtml is null or false ? ContentType.PlainText : ContentType.Html;
            msg.Message = emailEntity.Message;
            msg.Variables = [];
        }
        
        var clientId = emailEntity.ClientId?.ToString(CultureInfo.InvariantCulture);
        if (clientId != null)
            msg.Variables.Add("etl:clientId", clientId);

        return msg;
    }

    public async Task AddEventIdAsync(EmailMessageEvent messageEvent, CancellationToken cancellationToken = default)
        => await eventRepository.AddEventIdAsync(long.Parse(messageEvent.Reference!),
            messageEvent.Id,
            MessageType.Email,
            cancellationToken
        );

    public async Task SetMessageStatusAsync(Guid eventId, NotifyStatus status, string? statusMessage = null,
        CancellationToken cancellationToken = default)
    {
        var messageId = await eventRepository.FindMessageIdAsync(eventId, MessageType.Email, cancellationToken);
        if (messageId == null)
        {
            throw new InvalidOperationException($"Message with event ID {eventId} not found.");
        }

        await emailRepository.SetMessageStatusAsync(messageId.Value, status, statusMessage, cancellationToken);
    }

    public Task SetMessageStatusAsync(string reference, NotifyStatus status, string? statusMessage,
        CancellationToken cancellationToken = default)
    {
        if (!long.TryParse(reference, out var messageId))
            throw new InvalidOperationException($"Invalid message reference: {reference}");

        return emailRepository.SetMessageStatusAsync(messageId, status, statusMessage, cancellationToken);
    }
}
