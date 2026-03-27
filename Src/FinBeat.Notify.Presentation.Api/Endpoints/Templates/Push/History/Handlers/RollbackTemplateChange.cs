using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;

namespace FinBeat.Notify.Presentation.Api.Endpoints.Templates.Push.History.Handlers;

using Domain.Database.Repositories;

internal static class RollbackTemplateChange
{
    /// <summary>
    /// Rollback template change by ID.
    /// </summary>
    /// <param name="id" example="123">History entry ID.</param>
    internal static async ValueTask<Results<Ok, NotFound>> Handler(
        [FromServices] IPushTemplateHistoryRepository repository,
        [FromRoute] long id,
        CancellationToken cancellationToken
    )
    {
        if (!await repository.RollbackAsync(id, cancellationToken)) return TypedResults.NotFound();

        return TypedResults.Ok();
    }
}
