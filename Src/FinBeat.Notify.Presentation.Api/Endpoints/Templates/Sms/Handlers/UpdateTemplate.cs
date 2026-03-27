using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;

namespace FinBeat.Notify.Presentation.Api.Endpoints.Templates.Sms.Handlers;

using Domain.Database.Repositories;
using FinBeat.Notify.Domain.Models.Dto.Templates.Sms;
using FinBeat.Notify.Domain.Models.Entities.Sms;

internal static partial class UpdateTemplate
{
    /// <summary>
    /// Update existing sms template.
    /// </summary>
    /// <param name="id" example="7D9EADA8-F7ED-48B8-B616-FD3E94878B1D">Unique identifier of the sms template.</param>
    internal static async ValueTask<Results<Ok<TemplateSmsResultDto>, NotFound>> Handler(
        [FromServices] ISmsTemplateRepository templateRepository,
        [FromRoute] Guid id,
        [FromBody] UpdateTemplateSmsDto template,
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
        public static partial TemplateSmsResultDto ToDto(SmsTemplateEntity entity);
        public static partial void ApplyUpdate([MappingTarget] SmsTemplateEntity entity, UpdateTemplateSmsDto dto);
    }
}
