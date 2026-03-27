using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Wolverine;

namespace FinBeat.Notify.Application.Intermediate.Requests;

using Domain.Database.Repositories;
using Domain.Models.Dto.Messaging;
using Domain.Models.Entities.Email;
using Domain.Models.Intermediate.Requests;
using Events;

public sealed class TemplateEmailMessageRequestHandler(
    IActivitySourceFactory activityFactory,
    IEmailTemplateRepository templateRepository,
    IMessageBus producer
) : IRequestHandler<TemplateEmailMessageRequest, TemplateEmailMessageEventOrError>
{
    private readonly ActivitySource _activitySource = activityFactory.Create(ApplicationLayer.Name);

    public async ValueTask<TemplateEmailMessageEventOrError> Handle(TemplateEmailMessageRequest request,
        CancellationToken cancellationToken)
    {
        using var activity = _activitySource.StartActivity(nameof(TemplateEmailMessageRequestHandler));

        var id = Ulid.NewUlid().ToGuid();
        activity?.SetTag("message.id", id);

        var template = await templateRepository.FindValueByTemplateIdAsync(
            request.Message.TemplateId,
            cancellationToken
        );

        if (template is null)
        {
            activity?.SetStatus(ActivityStatusCode.Error, "Template not found");
            return new TemplateEventRequestError(new ProblemDetails
            {
                Title = "Template not found",
                Detail = $"Email template with ID '{request.Message.TemplateId}' does not exist.",
                Status = StatusCodes.Status404NotFound,
            }, id);
        }

        var messageEvent = Mapper.ToEvent(request.Message, template, id, request.ClientId, activity);
        await producer.PublishAsync(messageEvent);

        activity?.SetStatus(ActivityStatusCode.Ok);
        return messageEvent;
    }

    private static class Mapper
    {
        public static EmailMessageEvent ToEvent(TemplateEmailMessageDto dto,
            EmailTemplateEntity template, Guid id, Guid? clientId, Activity? activity) => new()
        {
            Id = id,
            ClientId = clientId,
            Reference = dto.Reference,
            Bcc = dto.Bcc,
            To = dto.To,
            Message = template.Text,
            From = template.From,
            Subject = template.Subject,
            ContentType = template.IsHtml ? ContentType.Html : ContentType.PlainText,
            Variables = dto.Variables,
            IsTemplate = true,
            Attachments = dto.Attachments,
            Activity = activity?.Context
        };
    }
}
