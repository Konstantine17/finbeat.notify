using OneOf;

namespace FinBeat.Notify.Domain.Models.Intermediate.Requests;

using Dto.Messaging;
using Events;

[ExcludeFromCodeCoverage, GenerateOneOf]
public sealed partial class TemplateEmailMessageEventOrError : OneOfBase<EmailMessageEvent, TemplateEventRequestError>;

public sealed record TemplateEmailMessageRequest(TemplateEmailMessageDto Message, Guid? ClientId)
    : IRequest<TemplateEmailMessageEventOrError>;
