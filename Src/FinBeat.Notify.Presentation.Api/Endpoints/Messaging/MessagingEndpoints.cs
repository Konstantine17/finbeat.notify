namespace FinBeat.Notify.Presentation.Api.Endpoints.Messaging;

using Email;
using Push;
using Sms;
using Status;

public static class MessagingEndpoints
{
    public static IEndpointRouteBuilder MapMessagingEndpoints(this IEndpointRouteBuilder builder)
    {
        var group = builder.MapGroup("messaging");

        group.MapSendEmailEndpoints();
        group.MapSendSmsEndpoints();
        group.MapSendPushEndpoints();

        group.MapStatusEndpoints();

        return builder;
    }
}
