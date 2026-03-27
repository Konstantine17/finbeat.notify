using System.Security.Claims;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;

namespace FinBeat.Notify.Presentation.Api.Endpoints.Templates.Email.Handlers;

using Domain.Database.Repositories;
using Domain.Models.Dto.Templates.Email;
using Domain.Models.Entities.Email;
using Utilities;

internal static partial class GetTemplateById
{
    /// <summary>
    /// Retrieve email template by its ID.
    /// </summary>
    /// <param name="id" example="7D9EADA8-F7ED-48B8-B616-FD3E94878B1D">Unique identifier of the email template.</param>
    internal static async ValueTask<Results<Ok<TemplateEmailResultDto>, NotFound>> GetTemplateByIdHandler(
        [FromServices] IEmailTemplateRepository templateRepository,
        [FromServices] IActivitySourceFactory activitySourceFactory,
        [FromRoute] Guid id,
        CancellationToken cancellationToken
    )
    {
        var activitySource = activitySourceFactory.Create(PresentationLayer.Name);
        using var activity = activitySource.StartActivity(ActivityKind.Client);
        activity?.SetTag("user", Guid.Empty.ToString());
        activity?.SetTag("template.id", id.ToString());
        var entity = await templateRepository.FindValueAsync(id, cancellationToken);
        if (entity is null)
        {
            activity?.SetStatus(ActivityStatusCode.Error, "Template not found");
            return TypedResults.NotFound();
        }

        activity?.SetTag("template.nameId", entity.TemplateId);
        return TypedResults.Ok(Mapper.ToDto(entity));
    }

    [Mapper(RequiredMappingStrategy = RequiredMappingStrategy.None), ExcludeFromCodeCoverage]
    internal static partial class Mapper
    {
        [MapProperty(nameof(EmailTemplateEntity.Text), nameof(TemplateEmailResultDto.Body))]
        public static partial TemplateEmailResultDto ToDto(EmailTemplateEntity entity);
    }
}
