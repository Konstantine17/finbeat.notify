using System.Security.Claims;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;

namespace FinBeat.Notify.Presentation.Api.Endpoints.Templates.Email.Handlers;

using Domain.Database.Repositories;
using Utilities;

internal static class DeleteTemplate
{
    /// <summary>
    /// Delete email template by its ID.
    ///</summary>
    /// <param name="id" example="7D9EADA8-F7ED-48B8-B616-FD3E94878B1D">Unique identifier of the email template.</param>
    internal static async ValueTask<Results<NoContent, ProblemHttpResult>> DeleteTemplateHandler(
        [FromServices] IEmailTemplateRepository templateRepository,
        [FromServices] IActivitySourceFactory activitySourceFactory,
        [FromRoute] Guid id,
        CancellationToken cancellationToken
    )
    {
        var activitySource = activitySourceFactory.Create(PresentationLayer.Name);
        using var activity = activitySource.StartActivity(ActivityKind.Client);
        activity?.SetTag("user", Guid.Empty.ToString());
        activity?.SetTag("template.id", id.ToString());

        var entity = await templateRepository.FindValueAsync(id, cancellationToken);
        if (entity is null)
        {
            activity?.SetStatus(ActivityStatusCode.Error, "Template not found");
            return TypedResults.Problem(
                title: "Template not found",
                detail: $"Template with ID {id} does not exist.",
                statusCode: StatusCodes.Status404NotFound
            );
        }

        activity?.SetTag("template.nameId", entity.TemplateId);

        entity.DeletedAt = DateTimeOffset.UtcNow;
        entity.IsDeleted = true;
        await templateRepository.UpdateValueAsync(entity, cancellationToken);

        activity?.SetStatus(ActivityStatusCode.Ok);
        return TypedResults.NoContent();
    }
}
