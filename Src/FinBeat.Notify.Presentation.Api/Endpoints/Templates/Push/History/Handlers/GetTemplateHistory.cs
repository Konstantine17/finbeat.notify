using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;

namespace FinBeat.Notify.Presentation.Api.Endpoints.Templates.Push.History.Handlers;

using Domain.Database.Repositories;
using FinBeat.Notify.Domain.Models.Dto.Templates.Push.History;
using FinBeat.Notify.Domain.Models.Entities.Push;

internal static partial class GetTemplateHistory
{
    /// <summary>
    /// Get specific push template history entry by its ID.
    /// </summary>
    /// <param name="id" example="123">History entry ID.</param>
    internal static async ValueTask<Results<Ok<TemplatePushHistoryResultDto>, NotFound>> Handler(
        [FromServices] IPushTemplateHistoryRepository repository,
        [FromRoute] long id,
        CancellationToken cancellationToken
        )
    {
        var entity = await repository.FindValueAsync(id, cancellationToken);
        return entity is null
            ? TypedResults.NotFound()
            : TypedResults.Ok(Mapper.ToDto(entity));
    }

    [Mapper, ExcludeFromCodeCoverage]
    internal static partial class Mapper
    {
        [MapProperty(nameof(PushTemplateHistoryEntity.Text), nameof(TemplatePushHistoryResultDto.Body))]
        [MapperIgnoreSource(nameof(PushTemplateHistoryEntity.TemplateIdNormalized))]
        public static partial TemplatePushHistoryResultDto ToDto(PushTemplateHistoryEntity entity);
    }
}
