namespace FinBeat.Notify.Presentation.Api.Endpoints.Templates;

using Email;
using Sms;
using Push;

public static class TemplateEndpoints
{
    public static IEndpointRouteBuilder MapTemplateEndpoints(this IEndpointRouteBuilder builder)
    {
        var group = builder.MapGroup("templates");
        group.MapEmailTemplatesEndpoints();
        group.MapSmsTemplatesEndpoints();
        group.MapPushTemplatesEndpoints();
        return builder;
    }
}
