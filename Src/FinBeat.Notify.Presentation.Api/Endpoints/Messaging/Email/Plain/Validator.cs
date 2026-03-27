namespace FinBeat.Notify.Presentation.Api.Endpoints.Messaging.Email.Plain;

using FluentValidation;

using FinBeat.Notify.Domain.Models.Dto.Messaging;

[UsedImplicitly]
public class PlainEmailMessageValidator : AbstractValidator<PlainEmailMessageDto>
{
    public PlainEmailMessageValidator()
    {
        RuleFor(m => m.Subject)
            .NotEmpty();

        RuleFor(m => m.From)
            .EmailAddress();

        RuleFor(m => m.To)
            .EmailAddress();

        RuleFor(m => m.Body)
            .NotEmpty();

        RuleFor(m => m.Reference)
            .Must(reference => string.IsNullOrWhiteSpace(reference) || !string.IsNullOrWhiteSpace(reference))
            .WithMessage("Reference cannot be empty when provided.");

        RuleFor(m =>m.ClientId)
            .Must(clientId => string.IsNullOrWhiteSpace(clientId) || !string.IsNullOrWhiteSpace(clientId))
            .WithMessage("ClientId cannot be empty when provided.");
    }
}
