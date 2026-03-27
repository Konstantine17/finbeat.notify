using Microsoft.AspNetCore.Http.HttpResults;

namespace FinBeat.Notify.Presentation.Api.Endpoints.Templates.Email;

using Handlers;
using History;
using Utilities;

public static partial class TemplateEmailEndpoints
{
    public static IEndpointRouteBuilder MapEmailTemplatesEndpoints(this IEndpointRouteBuilder builder)
    {
        var group = builder.MapGroup("email")
            .WithOpenApi()
            .WithTags("Templates Email");
        group.MapGet(string.Empty, GetTemplateList.GetTemplateListHandler)
            .AddValidationFilter();
        group.MapGet("{id:guid}", GetTemplateById.GetTemplateByIdHandler);
        group.MapPost(string.Empty, CreateTemplate.CreateTemplateHandler)
            .ProducesValidationProblem();
        group.MapPut("{id:guid}", UpdateTemplate.UpdateTemplateHandler)
            .ProducesValidationProblem();
        group.MapDelete("{id:guid}", DeleteTemplate.DeleteTemplateHandler)
            .Produces<NoContent>()
            .ProducesProblem(StatusCodes.Status404NotFound);

        group.MapTemplateEmailHistoryEndpoints();

        return builder;
    }
}
