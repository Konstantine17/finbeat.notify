using Microsoft.AspNetCore.Mvc;

namespace FinBeat.Notify.Domain.Models.Intermediate.Requests;

public sealed record TemplateEventRequestError(ProblemDetails Problem, Guid MessageId);
