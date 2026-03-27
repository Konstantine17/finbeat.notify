using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;

namespace FinBeat.Notify.Presentation.Api.Endpoints.Templates.Sms.History.Handlers;

using Domain.Database.Repositories;
using FinBeat.Notify.Domain.Models.Dto.Templates.Sms.History;
using FinBeat.Notify.Domain.Models.Entities.Sms;

internal static partial class GetTemplateHistory
{
    /// <summary>
    /// Get specific sms template history entry by its ID.
    /// </summary>
    /// <param name="id" example="123">History entry ID.</param>
    internal static async ValueTask<Results<Ok<TemplateSmsHistoryResultDto>, NotFound>> Handler(
        [FromServices] ISmsTemplateHistoryRepository repository,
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
        [MapperIgnoreSource(nameof(SmsTemplateHistoryEntity.TemplateIdNormalized))]
        public static partial TemplateSmsHistoryResultDto ToDto(SmsTemplateHistoryEntity entity);
    }
}
