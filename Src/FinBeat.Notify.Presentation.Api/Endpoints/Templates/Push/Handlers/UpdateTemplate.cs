using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;

namespace FinBeat.Notify.Presentation.Api.Endpoints.Templates.Push.Handlers;

using Domain.Database.Repositories;
using FinBeat.Notify.Domain.Models.Dto.Templates.Push;
using FinBeat.Notify.Domain.Models.Entities.Push;

internal static partial class UpdateTemplate
{
    /// <summary>
    /// Update existing push template.
    /// </summary>
    /// <param name="id" example="7D9EADA8-F7ED-48B8-B616-FD3E94878B1D">Unique identifier of the push template.</param>
    internal static async ValueTask<Results<Ok<TemplatePushResultDto>, NotFound>> Handler(
        [FromServices] IPushTemplateRepository templateRepository,
        [FromRoute] Guid id,
        [FromBody] UpdateTemplatePushDto template,
        CancellationToken cancellationToken
    )
    {
        var entity = await templateRepository.FindValueAsync(id, cancellationToken);
        if (entity is null) return TypedResults.NotFound();

        Mapper.ApplyUpdate(entity, template);

        var updatedEntity = await templateRepository.UpdateValueAsync(entity, cancellationToken);
        return TypedResults.Ok(Mapper.ToDto(updatedEntity));
    }


    [Mapper(RequiredMappingStrategy = RequiredMappingStrategy.None), ExcludeFromCodeCoverage]
    public static partial class Mapper
    {
        [MapProperty(nameof(PushTemplateEntity.Text), nameof(TemplatePushResultDto.Body))]
        public static partial TemplatePushResultDto ToDto(PushTemplateEntity entity);

        [MapProperty(nameof(UpdateTemplatePushDto.Body), nameof(PushTemplateEntity.Text))]
        public static partial void ApplyUpdate([MappingTarget] PushTemplateEntity entity, UpdateTemplatePushDto dto);
    }
}
