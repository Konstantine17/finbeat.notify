using System.Security.Claims;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;

namespace FinBeat.Notify.Presentation.Api.Endpoints.Templates.Email.History.Handlers;

using Domain.Database.Repositories;
using Domain.Models.Dto.Templates.Email.History;
using Domain.Models.Entities.Email;
using Utilities;

internal static partial class GetTemplateHistory
{
    /// <summary>
    /// Get specific email template history entry by its ID.
    /// </summary>
    /// <param name="id" example="123">History entry ID.</param>
    internal static async ValueTask<Results<Ok<TemplateEmailHistoryResultDto>, NotFound>> GetTemplateHistoryHandler(
        [FromServices] IEmailTemplateHistoryRepository repository,
        [FromServices] IActivitySourceFactory activitySourceFactory,
        [FromRoute] long id,
        CancellationToken cancellationToken
        )
    {
        var activitySource = activitySourceFactory.Create(PresentationLayer.Name);
        using var activity = activitySource.StartActivity(ActivityKind.Client);
        activity?.SetTag("user", Guid.Empty.ToString());
        activity?.SetTag("history.id", id.ToString());
        var entity = await repository.FindValueAsync(id, cancellationToken);
        if (entity is null)
        {
            activity?.SetStatus(ActivityStatusCode.Error, "History entry not found");
            return TypedResults.NotFound();
        }

        activity?.SetTag("template.nameId", entity.TemplateId);
        activity?.SetTag("template.id", entity.EntityId.ToString());
        
        activity?.SetStatus(ActivityStatusCode.Ok);
        return TypedResults.Ok(Mapper.ToDto(entity));
    }

    [Mapper, ExcludeFromCodeCoverage]
    internal static partial class Mapper
    {
        [MapProperty(nameof(EmailTemplateHistoryEntity.Text), nameof(TemplateEmailHistoryResultDto.Body))]
        [MapperIgnoreSource(nameof(EmailTemplateHistoryEntity.TemplateIdNormalized))]
        public static partial TemplateEmailHistoryResultDto ToDto(EmailTemplateHistoryEntity entity);
    }
}
