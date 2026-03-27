namespace FinBeat.Notify.Presentation.Api.Endpoints.Templates.Sms.History;

using Handlers;
using Utilities;

public static partial class TemplateSmsHistoryEndpoints
{
    public static IEndpointRouteBuilder MapTemplateSmsHistoryEndpoints(this IEndpointRouteBuilder builder)
    {
        var group = builder.MapGroup("history");
        group.MapGet(string.Empty, GetTemplateHistoryList.Handler)
            .AddValidationFilter();
        group.MapGet("{id:long}", GetTemplateHistory.Handler);
        group.MapPatch("{id:long}/rollback", RollbackTemplateChange.Handler);

        return builder;
    }
}
