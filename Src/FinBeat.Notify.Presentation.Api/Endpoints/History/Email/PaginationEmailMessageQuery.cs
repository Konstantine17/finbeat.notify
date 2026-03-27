using FinBeat.Notify.Domain.Models.Contracts;
using FluentValidation;
using Microsoft.AspNetCore.Mvc;

namespace FinBeat.Notify.Presentation.Api.Endpoints.History.Email;

/// <summary>
/// Represents a query for pagination parameters.
/// </summary>
public class PaginationEmailMessageQuery : PaginationHistoryQueryBase, IMessageHistoryFilterWithFrom
{
    /// <summary>
    /// A filter to apply to the "from" field in the query. This is used to filter results based on a specific condition.
    /// </summary>
    /// <example>noreply@finbeat.tech</example>
    [FromQuery]
    public string? From { get; set; }
}

[UsedImplicitly]
public class PaginationEmailQueryValidator : AbstractValidator<PaginationEmailMessageQuery>
{
    public PaginationEmailQueryValidator()
    {
        RuleFor(x => x.Page).GreaterThanOrEqualTo(1);
        RuleFor(x => x.PageSize).InclusiveBetween(1, 100);
    }
}
