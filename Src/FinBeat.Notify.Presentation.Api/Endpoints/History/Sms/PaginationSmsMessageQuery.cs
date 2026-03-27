using FluentValidation;
using Microsoft.AspNetCore.Mvc;

namespace FinBeat.Notify.Presentation.Api.Endpoints.History.Sms;

/// <summary>
/// Represents a query for pagination parameters.
/// </summary>
public class PaginationSmsMessageQuery : PaginationHistoryQueryBase
{

}

[UsedImplicitly]
public class PaginationSmsQueryValidator : AbstractValidator<PaginationSmsMessageQuery>
{
    public PaginationSmsQueryValidator()
    {
        RuleFor(x => x.Page).GreaterThanOrEqualTo(1);
        RuleFor(x => x.PageSize).InclusiveBetween(1, 100);
    }
}
