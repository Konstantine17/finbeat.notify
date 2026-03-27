using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Wolverine;

namespace FinBeat.Notify.Application.Intermediate.Requests;

using Domain.Database.Repositories;
using Domain.Models.Dto.Messaging;
using Domain.Models.Entities.Sms;
using Domain.Models.Intermediate.Requests;
using Events;

public sealed class TemplateSmsMessageRequestHandler(
    IActivitySourceFactory activityFactory,
    IMessageBus producer,
    ISmsTemplateRepository templateRepository
) : IRequestHandler<TemplateSmsMessageRequest, TemplateSmsMessageEventOrError>
{
    private readonly ActivitySource _activitySource = activityFactory.Create(ApplicationLayer.Name);

    public async ValueTask<TemplateSmsMessageEventOrError> Handle(TemplateSmsMessageRequest request,
        CancellationToken cancellationToken)
    {
        using var activity = _activitySource.StartActivity(nameof(TemplateSmsMessageRequestHandler));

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
                Detail = $"Sms template with ID '{request.Message.TemplateId}' does not exist.",
                Status = StatusCodes.Status404NotFound,
            }, id);
        }

        var messageEvent = Mapper.ToEvent(request.Message, id, request.ClientId, template, activity);
        await producer.PublishAsync(messageEvent);

        activity?.SetStatus(ActivityStatusCode.Ok);
        return messageEvent;
    }

    [ExcludeFromCodeCoverage]
    private static class Mapper
    {
        public static SmsMessageEvent ToEvent(SmsRequestDto dto, Guid id, Guid? clientId, SmsTemplateEntity entity, Activity? activity)
            => new()
            {
                Id = id,
                ClientId = clientId,
                Reference = dto.Reference,
                From = string.IsNullOrWhiteSpace(entity.From) ? string.Empty : entity.From,
                To = dto.To,
                Message = entity.Text,
                Variables = dto.Variables,
                IsTemplate = true,
                Activity = activity?.Context,
            };
    }
}
