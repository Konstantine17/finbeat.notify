using OneOf;

namespace FinBeat.Notify.Domain.Models.Intermediate.Requests;

using Dto.Messaging;
using Events;

[ExcludeFromCodeCoverage, GenerateOneOf]
public sealed partial class TemplateSmsMessageEventOrError : OneOfBase<SmsMessageEvent, TemplateEventRequestError>;

public sealed record TemplateSmsMessageRequest(SmsRequestDto Message, Guid? ClientId) : IRequest<TemplateSmsMessageEventOrError>;
