using FluentValidation;

namespace FinBeat.Notify.Presentation.Api.Endpoints.WebHook;

[UsedImplicitly]
public class RegisterWebHookValidator : AbstractValidator<Request>
{
    public RegisterWebHookValidator()
    {
        RuleFor(x => x.CallbackUrl)
            .NotEmpty().WithMessage("Callback URL is required.")
            .Must(url => Uri.TryCreate(url, UriKind.Absolute, out _))
            .WithMessage("Invalid Callback URL format.");

        RuleFor(x => x.Description)
            .NotEmpty().WithMessage("Description is required.")
            .MaximumLength(500).WithMessage("Description cannot exceed 500 characters.");
    }
}
