using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;

namespace FinBeat.Notify.Presentation.Api.Endpoints.Templates.Push.Handlers;

using Domain.Database.Repositories;

internal static class DeleteTemplate
{
    /// <summary>
    /// Delete push template by its ID.
    ///</summary>
    /// <param name="id" example="7D9EADA8-F7ED-48B8-B616-FD3E94878B1D">Unique identifier of the push template.</param>
    internal static async ValueTask<Results<NoContent, NotFound>> Handler(
        [FromServices] IPushTemplateRepository templateRepository,
        [FromRoute] Guid id,
        CancellationToken cancellationToken
    )
    {
        var entity = await templateRepository.FindValueAsync(id, cancellationToken);
        if (entity is null) return TypedResults.NotFound();

        entity.DeletedAt = DateTimeOffset.UtcNow;
        entity.IsDeleted = true;
        await templateRepository.UpdateValueAsync(entity, cancellationToken);

        return TypedResults.NoContent();
    }
}
