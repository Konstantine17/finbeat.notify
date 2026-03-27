using OneOf;

namespace FinBeat.Notify.Domain.Models.Intermediate.Requests;

using Dto.Messaging;
using Events;

[ExcludeFromCodeCoverage, GenerateOneOf]
public sealed partial class TemplatePushMessageEventOrError : OneOfBase<PushMessageEvent, TemplateEventRequestError>;

public sealed record TemplatePushMessageRequest(PushRequestDto Message, Guid? ClientId) : IRequest<TemplatePushMessageEventOrError>;
