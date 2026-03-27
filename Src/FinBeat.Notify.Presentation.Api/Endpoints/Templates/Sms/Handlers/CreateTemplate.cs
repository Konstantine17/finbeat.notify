using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;

namespace FinBeat.Notify.Presentation.Api.Endpoints.Templates.Sms.Handlers;

using Domain.Database.Repositories;
using FinBeat.Notify.Domain.Models.Dto.Templates.Sms;
using FinBeat.Notify.Domain.Models.Entities.Sms;

internal static partial class CreateTemplate
{
    /// <summary>
    /// Create new sms template.
    /// </summary>
    internal static async ValueTask<Ok<TemplateSmsResultDto>> Handler(
        [FromServices] ISmsTemplateRepository templateRepository,
        [FromBody] TemplateSmsCreateDto template,
        CancellationToken cancellationToken
    )
    {
        var createdEntity = await templateRepository.InsertValueAsync(Mapper.ToEntity(template), cancellationToken);
        return TypedResults.Ok(Mapper.ToDto(createdEntity));
    }

    [Mapper(RequiredMappingStrategy = RequiredMappingStrategy.None), ExcludeFromCodeCoverage]
    internal static partial class Mapper
    {
        public static partial TemplateSmsResultDto ToDto(SmsTemplateEntity entity);

        [MapperIgnoreTarget(nameof(SmsTemplateEntity.Id))]
        [MapValue(nameof(SmsTemplateEntity.CreatedAt), Use = nameof(CurrentDate))]
        [MapProperty(nameof(TemplateSmsCreateDto.TemplateId),
            nameof(SmsTemplateEntity.TemplateIdNormalized),
            Use = nameof(NormalizedTemplateId))]
        public static partial SmsTemplateEntity ToEntity(TemplateSmsCreateDto dto);

        private static DateTimeOffset CurrentDate() => DateTimeOffset.UtcNow;
        private static string NormalizedTemplateId(string templateId) => templateId.Trim().ToLowerInvariant();
    }
}
