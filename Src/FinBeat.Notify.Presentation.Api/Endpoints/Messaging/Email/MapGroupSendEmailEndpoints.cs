namespace FinBeat.Notify.Presentation.Api.Endpoints.Messaging.Email;
using Template;
using Plain;

internal static class MapGroupSendEmailEndpoints
{
    public static IEndpointRouteBuilder MapSendEmailEndpoints(this IEndpointRouteBuilder builder)
    {
        var emailGroup = builder.MapGroup("/send/email");

        emailGroup.MapSendPlainEmailEndpoint();
        emailGroup.MapSendTemplateEmailEndpoint();
        
        return builder;
    }
}
