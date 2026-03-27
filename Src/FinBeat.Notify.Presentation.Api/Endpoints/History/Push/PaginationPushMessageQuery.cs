using FluentValidation;

namespace FinBeat.Notify.Presentation.Api.Endpoints.History.Push;

/// <summary>
/// Represents a query for pagination parameters.
/// </summary>
public class PaginationPushMessageQuery : PaginationHistoryQueryBase
{

}

[UsedImplicitly]
public class PaginationPushQueryValidator : AbstractValidator<PaginationPushMessageQuery>
{
    public PaginationPushQueryValidator()
    {
        RuleFor(x => x.Page).GreaterThanOrEqualTo(1);
        RuleFor(x => x.PageSize).InclusiveBetween(1, 100);
    }
}
