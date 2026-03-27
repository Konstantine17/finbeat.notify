using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;

namespace FinBeat.Notify.Presentation.Api.Endpoints.Templates.Sms.Handlers;

using Domain.Database.Repositories;
using FinBeat.Notify.Domain.Models.Dto.Templates.Sms;
using FinBeat.Notify.Domain.Models.Entities.Sms;

internal static partial class GetTemplateById
{
    /// <summary>
    /// Retrieve sms template by its ID.
    /// </summary>
    /// <param name="id" example="7D9EADA8-F7ED-48B8-B616-FD3E94878B1D">Unique identifier of the sms template.</param>
    internal static async ValueTask<Results<Ok<TemplateSmsResultDto>, NotFound>> Handler(
        [FromServices] ISmsTemplateRepository templateRepository,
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
        public static partial TemplateSmsResultDto ToDto(SmsTemplateEntity entity);
    }
}
