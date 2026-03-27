using FluentValidation;

namespace FinBeat.Notify.Presentation.Api.Endpoints.Messaging.Push;

using FinBeat.Notify.Domain.Models.Dto.Messaging;

[UsedImplicitly]
public class PushMessageValidator : AbstractValidator<PushRequestDto>
{
    public PushMessageValidator()
    {
        RuleFor(m => m.TemplateId)
            .NotEmpty();

        RuleFor(m => m.To)
            .NotEmpty();

        RuleFor(m => m.Reference)
            .Must(reference => string.IsNullOrWhiteSpace(reference) || !string.IsNullOrWhiteSpace(reference))
            .WithMessage("Reference cannot be empty when provided.");
    }
}
