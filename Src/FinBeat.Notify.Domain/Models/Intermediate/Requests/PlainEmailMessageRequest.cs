namespace FinBeat.Notify.Domain.Models.Intermediate.Requests;

using Dto.Messaging;
using Events;

public sealed record PlainEmailMessageRequest(PlainEmailMessageDto Message, Guid? ClientId)
    : IRequest<EmailMessageEvent>;
