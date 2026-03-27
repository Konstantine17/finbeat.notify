namespace FinBeat.Notify.Presentation.Api.Endpoints.Messaging.Email.Template;

using FluentValidation;

using FinBeat.Notify.Domain.Models.Dto.Messaging;

[UsedImplicitly]
public class TemplateEmailMessageValidator : AbstractValidator<TemplateEmailMessageDto>
{
    public TemplateEmailMessageValidator()
    {
        RuleFor(m => m.TemplateId)
            .NotEmpty();

        RuleFor(m => m.To)
            .EmailAddress();

        RuleFor(m => m.Reference)
            .Must(reference => string.IsNullOrWhiteSpace(reference) || !string.IsNullOrWhiteSpace(reference))
            .WithMessage("Reference cannot be empty when provided.");

        RuleFor(m =>m.ClientId)
            .Must(clientId => string.IsNullOrWhiteSpace(clientId) || !string.IsNullOrWhiteSpace(clientId))
            .WithMessage("ClientId cannot be empty when provided.");
    }
}
