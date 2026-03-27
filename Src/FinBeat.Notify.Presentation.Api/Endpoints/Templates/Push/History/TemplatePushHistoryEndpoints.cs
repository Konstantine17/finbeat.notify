namespace FinBeat.Notify.Presentation.Api.Endpoints.Templates.Push.History;

using Handlers;
using Utilities;

public static partial class TemplatePushHistoryEndpoints
{
    public static IEndpointRouteBuilder MapTemplatePushHistoryEndpoints(this IEndpointRouteBuilder builder)
    {
        var group = builder.MapGroup("history");
        group.MapGet(string.Empty, GetTemplateHistoryList.Handler)
            .AddValidationFilter();
        group.MapGet("{id:long}", GetTemplateHistory.Handler);
        group.MapPatch("{id:long}/rollback", RollbackTemplateChange.Handler);

        return builder;
    }
}
