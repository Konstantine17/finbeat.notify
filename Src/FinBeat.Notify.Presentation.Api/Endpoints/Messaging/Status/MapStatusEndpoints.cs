namespace FinBeat.Notify.Presentation.Api.Endpoints.Messaging.Status;

using ByClientId;
using ByMessageId;

internal static class StatusEndpoints
{
    internal static IEndpointRouteBuilder MapStatusEndpoints(this IEndpointRouteBuilder builder)
    {
        var group = builder.MapGroup("/status");
        group.MapGetByMessageIdEndpoint();
        group.MapSetStatusByMessageIdEndpoint();
        group.MapGetByClientIdEndpoint();
        return builder;
    }
}
