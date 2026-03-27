namespace FinBeat.Notify.Presentation.Api.Endpoints.Templates.Push;

using Handlers;
using History;
using Utilities;

public static partial class TemplatePushEndpoints
{
    public static IEndpointRouteBuilder MapPushTemplatesEndpoints(this IEndpointRouteBuilder builder)
    {
        var group = builder.MapGroup("push")
            .WithOpenApi()
            .WithTags("Templates Push");
        group.MapGet(string.Empty, GetTemplateList.Handler)
            .AddValidationFilter();
        group.MapGet("{id:guid}", GetTemplateById.Handler);
        group.MapPost(string.Empty, CreateTemplate.Handler);
        group.MapPut("{id:guid}", UpdateTemplate.Handler);
        group.MapDelete("{id:guid}", DeleteTemplate.Handler);

        group.MapTemplatePushHistoryEndpoints();

        return builder;
    }
}
