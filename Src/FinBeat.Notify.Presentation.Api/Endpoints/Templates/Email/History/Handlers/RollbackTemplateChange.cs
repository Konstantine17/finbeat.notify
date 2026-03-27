using System.Security.Claims;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;

namespace FinBeat.Notify.Presentation.Api.Endpoints.Templates.Email.History.Handlers;

using Domain.Database.Repositories;
using Utilities;

internal static class RollbackTemplateChange
{
    /// <summary>
    /// Rollback template change by ID.
    /// </summary>
    /// <param name="id" example="123">History entry ID.</param>
    internal static async ValueTask<Results<Ok, NotFound>> RollbackTemplateChangeHandler(
        [FromServices] IEmailTemplateHistoryRepository repository,
        [FromServices] IActivitySourceFactory activitySourceFactory,
        [FromRoute] long id,
        CancellationToken cancellationToken
    )
    {
        var activitySource = activitySourceFactory.Create(PresentationLayer.Name);
        using var activity = activitySource.StartActivity(ActivityKind.Client);
        activity?.SetTag("user", Guid.Empty.ToString());
        activity?.SetTag("history.id", id.ToString());
        if (!await repository.RollbackAsync(id, cancellationToken))
        {
            activity?.SetStatus(ActivityStatusCode.Error, "Failed to rollback template change");
            return TypedResults.NotFound();
        }

        activity?.SetStatus(ActivityStatusCode.Ok);
        return TypedResults.Ok();
    }
}
