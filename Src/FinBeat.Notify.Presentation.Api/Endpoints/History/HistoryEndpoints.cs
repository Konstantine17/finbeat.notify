namespace FinBeat.Notify.Presentation.Api.Endpoints.History;

using Email;
using Push;
using Sms;
using Unified;


public static class HistoryEndpoints
{
    public static IEndpointRouteBuilder MapHistoryEndpoints(this IEndpointRouteBuilder builder)
    {
        var group = builder.MapGroup("history");
        
        group.MapUnifiedHistoryEndpoint();
        group.MapEmailHistoryEndpoint();
        group.MapSmsHistoryEndpoint();
        group.MapPushHistoryEndpoint();

        return builder;
    }
}
