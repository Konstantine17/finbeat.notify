using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;

namespace FinBeat.Notify.Presentation.Api.Endpoints.Templates.Push.Handlers;

using Domain.Database.Repositories;
using FinBeat.Notify.Domain.Models.Dto.Templates.Push;
using FinBeat.Notify.Domain.Models.Entities.Push;

internal static partial class CreateTemplate
{
    /// <summary>
    /// Create new push template.
    /// </summary>
    internal static async ValueTask<Ok<TemplatePushResultDto>> Handler(
        [FromServices] IPushTemplateRepository templateRepository,
        [FromBody] TemplatePushCreateDto template,
        CancellationToken cancellationToken
    )
    {
        var createdEntity = await templateRepository.InsertValueAsync(Mapper.ToEntity(template), cancellationToken);
        return TypedResults.Ok(Mapper.ToDto(createdEntity));
    }

    [Mapper(RequiredMappingStrategy = RequiredMappingStrategy.None), ExcludeFromCodeCoverage]
    internal static partial class Mapper
    {
        [MapProperty(nameof(PushTemplateEntity.Text), nameof(TemplatePushResultDto.Body))]
        public static partial TemplatePushResultDto ToDto(PushTemplateEntity entity);

        [MapperIgnoreTarget(nameof(PushTemplateEntity.Id))]
        [MapValue(nameof(PushTemplateEntity.CreatedAt), Use = nameof(CurrentDate))]
        [MapProperty(nameof(TemplatePushCreateDto.Body), nameof(PushTemplateEntity.Text))]
        [MapProperty(nameof(TemplatePushCreateDto.TemplateId),
            nameof(PushTemplateEntity.TemplateIdNormalized),
            Use = nameof(NormalizedTemplateId))]
        public static partial PushTemplateEntity ToEntity(TemplatePushCreateDto dto);

        private static DateTimeOffset CurrentDate() => DateTimeOffset.UtcNow;
        private static string NormalizedTemplateId(string templateId) => templateId.Trim().ToLowerInvariant();
    }
}
