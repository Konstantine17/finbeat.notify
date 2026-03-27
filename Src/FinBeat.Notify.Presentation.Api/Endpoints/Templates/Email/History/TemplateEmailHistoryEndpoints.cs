namespace FinBeat.Notify.Presentation.Api.Endpoints.Templates.Email.History;

using Handlers;
using Utilities;

public static partial class TemplateEmailHistoryEndpoints
{
    public static IEndpointRouteBuilder MapTemplateEmailHistoryEndpoints(this IEndpointRouteBuilder builder)
    {
        var group = builder.MapGroup("history");
        group.MapGet(string.Empty, GetTemplateHistoryList.GetTemplateHistoryListHandler)
            .AddValidationFilter();
        group.MapGet("{id:long}", GetTemplateHistory.GetTemplateHistoryHandler);
        group.MapPatch("{id:long}/rollback", RollbackTemplateChange.RollbackTemplateChangeHandler);

        return builder;
    }
}
