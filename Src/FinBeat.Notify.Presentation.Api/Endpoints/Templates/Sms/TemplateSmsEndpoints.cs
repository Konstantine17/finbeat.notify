namespace FinBeat.Notify.Presentation.Api.Endpoints.Templates.Sms;

using Handlers;
using History;
using Utilities;

public static partial class TemplateSmsEndpoints
{
    public static IEndpointRouteBuilder MapSmsTemplatesEndpoints(this IEndpointRouteBuilder builder)
    {
        var group = builder.MapGroup("sms")
            .WithOpenApi()
            .WithTags("Templates Sms");
        group.MapGet(string.Empty, GetTemplateList.Handler)
            .AddValidationFilter();
        group.MapGet("{id:guid}", GetTemplateById.Handler);
        group.MapPost(string.Empty, CreateTemplate.Handler);
        group.MapPut("{id:guid}", UpdateTemplate.Handler);
        group.MapDelete("{id:guid}", DeleteTemplate.Handler);

        group.MapTemplateSmsHistoryEndpoints();

        return builder;
    }
}
