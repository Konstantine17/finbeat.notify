using Wolverine;

namespace FinBeat.Notify.Application.Intermediate.Requests;

using Domain.Models.Dto.Messaging;
using Domain.Models.Intermediate.Requests;
using Events;

public sealed partial class PlainEmailMessageRequestHandler(
    IActivitySourceFactory activityFactory,
    IMessageBus producer
) : IRequestHandler<PlainEmailMessageRequest, EmailMessageEvent>
{
    private readonly ActivitySource _activitySource = activityFactory.Create(ApplicationLayer.Name);

    public async ValueTask<EmailMessageEvent> Handle(PlainEmailMessageRequest request,
        CancellationToken cancellationToken)
    {
        using var activity = _activitySource.StartActivity(nameof(PlainEmailMessageRequestHandler));

        var id = Ulid.NewUlid().ToGuid();
        activity?.SetTag("message.id", id);

        var messageEvent = Mapper.ToEvent(request.Message, id, request.ClientId, activity);
        await producer.PublishAsync(messageEvent);

        activity?.SetStatus(ActivityStatusCode.Ok);
        return messageEvent;
    }

    [ExcludeFromCodeCoverage]
    private static class Mapper
    {
        public static EmailMessageEvent ToEvent(PlainEmailMessageDto dto, Guid id, Guid? clientId, Activity? activity)
            => new()
            {
                IsTemplate = false,
                Message = dto.Body,
                Variables = new (),
                To = dto.To,
                From = dto.From,
                Subject = dto.Subject,
                Activity = activity?.Context,
                Id = id,
                Reference = dto.Reference,
                ClientId = clientId,
                ContentType = dto.IsBodyHtml is null or false ? ContentType.PlainText : ContentType.Html,
                Bcc = dto.Bcc,
                Attachments = dto.Attachments
            };
    }
}
