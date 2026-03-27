using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Wolverine;

namespace FinBeat.Notify.Application.Intermediate.Requests;

using Domain.Database.Repositories;
using Domain.Models.Dto.Messaging;
using Domain.Models.Entities.Push;
using Domain.Models.Intermediate.Requests;
using Events;

public sealed class TemplatePushMessageRequestHandler(
    IActivitySourceFactory activityFactory,
    IMessageBus producer,
    IPushTemplateRepository templateRepository
) : IRequestHandler<TemplatePushMessageRequest, TemplatePushMessageEventOrError>
{
    private readonly ActivitySource _activitySource = activityFactory.Create(ApplicationLayer.Name);

    public async ValueTask<TemplatePushMessageEventOrError> Handle(TemplatePushMessageRequest request,
        CancellationToken cancellationToken)
    {
        using var activity = _activitySource.StartActivity(nameof(TemplatePushMessageRequestHandler));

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
                Detail = $"Push template with ID '{request.Message.TemplateId}' does not exist.",
                Status = StatusCodes.Status404NotFound,
            }, id);
        }

        var messageEvent = Mapper.ToEvent(request.Message, id, request.ClientId, template, activity);
        await producer.PublishAsync(messageEvent);

        activity?.SetStatus(ActivityStatusCode.Ok);
        return messageEvent;
    }

    [ExcludeFromCodeCoverage]
    internal static class Mapper
    {
        public static PushMessageEvent ToEvent(PushRequestDto dto, Guid id, Guid? clientId, PushTemplateEntity entity, Activity? activity)
            => new()
            {
                Id = id,
                ClientId = clientId,
                Reference = dto.Reference,
                From = entity.From,
                To = dto.To,
                Title = entity.Title,
                Message = entity.Text,
                Variables = dto.Variables,
                IsTemplate = true,
                Activity = activity?.Context
            };
    }
}
