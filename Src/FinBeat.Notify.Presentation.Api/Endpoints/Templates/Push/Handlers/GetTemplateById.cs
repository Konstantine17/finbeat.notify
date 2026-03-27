using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;

namespace FinBeat.Notify.Presentation.Api.Endpoints.Templates.Push.Handlers;

using Domain.Database.Repositories;
using FinBeat.Notify.Domain.Models.Dto.Templates.Push;
using FinBeat.Notify.Domain.Models.Entities.Push;

internal static partial class GetTemplateById
{
    /// <summary>
    /// Retrieve push template by its ID.
    /// </summary>
    /// <param name="id" example="7D9EADA8-F7ED-48B8-B616-FD3E94878B1D">Unique identifier of the push template.</param>
    internal static async ValueTask<Results<Ok<TemplatePushResultDto>, NotFound>> Handler(
        [FromServices] IPushTemplateRepository templateRepository,
        [FromRoute] Guid id,
        CancellationToken cancellationToken
    )
    {
        var entity = await templateRepository.FindValueAsync(id, cancellationToken);
        return entity is null ? TypedResults.NotFound() : TypedResults.Ok(Mapper.ToDto(entity));
    }

    [Mapper(RequiredMappingStrategy = RequiredMappingStrategy.None), ExcludeFromCodeCoverage]
    internal static partial class Mapper
    {
        [MapProperty(nameof(PushTemplateEntity.Text), nameof(TemplatePushResultDto.Body))]
        public static partial TemplatePushResultDto ToDto(PushTemplateEntity entity);
    }
}
