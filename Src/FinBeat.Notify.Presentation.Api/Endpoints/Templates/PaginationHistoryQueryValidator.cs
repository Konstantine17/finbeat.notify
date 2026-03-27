using FluentValidation;

namespace FinBeat.Notify.Presentation.Api.Endpoints.Templates;

[UsedImplicitly]
public class PaginationHistoryQueryValidator : AbstractValidator<PaginationHistoryQuery>
{
    public PaginationHistoryQueryValidator()
    {
        RuleFor(x => x.Page).GreaterThanOrEqualTo(1);
        RuleFor(x => x.PageSize).InclusiveBetween(1, 100);
        RuleFor(x => x.OperationFilter)
            .Must(x => x == null || x.ToUpper() is "CREATE" or "UPDATE" or "DELETE");
    }
}
