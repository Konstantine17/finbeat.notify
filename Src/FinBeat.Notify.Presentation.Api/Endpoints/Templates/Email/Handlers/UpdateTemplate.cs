using System.Security.Claims;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;

namespace FinBeat.Notify.Presentation.Api.Endpoints.Templates.Email.Handlers;

using Domain.Database.Repositories;
using Domain.Models.Dto.Templates.Email;
using Domain.Models.Entities.Email;
using Utilities;

internal static partial class UpdateTemplate
{
    /// <summary>
    /// Update existing email template.
    /// </summary>
    /// <param name="id" example="7D9EADA8-F7ED-48B8-B616-FD3E94878B1D">Unique identifier of the email template.</param>
    internal static async ValueTask<Results<Ok<TemplateEmailResultDto>, NotFound>> UpdateTemplateHandler(
        [FromServices] IEmailTemplateRepository templateRepository,
        [FromServices] IActivitySourceFactory activitySourceFactory,
        [FromRoute] Guid id,
        [FromBody] UpdateTemplateEmailDto template,
        CancellationToken cancellationToken
    )
    {
        var activitySource = activitySourceFactory.Create(PresentationLayer.Name);
        using var activity = activitySource.StartActivity(ActivityKind.Client);
        activity?.SetTag("user", Guid.Empty.ToString());
        activity?.SetTag("template.id", id.ToString());
        activity?.SetTag("template.nameId", template.TemplateId);
        var entity = await templateRepository.FindValueAsync(id, cancellationToken);
        if (entity is null) return TypedResults.NotFound();

        Mapper.ApplyUpdate(entity, template);

        var updatedEntity = await templateRepository.UpdateValueAsync(entity, cancellationToken);
        return TypedResults.Ok(Mapper.ToDto(updatedEntity));
    }


    [Mapper(RequiredMappingStrategy = RequiredMappingStrategy.None), ExcludeFromCodeCoverage]
    public static partial class Mapper
    {
        [MapProperty(nameof(EmailTemplateEntity.Text), nameof(TemplateEmailResultDto.Body))]
        public static partial TemplateEmailResultDto ToDto(EmailTemplateEntity entity);

        [MapProperty(nameof(UpdateTemplateEmailDto.Body), nameof(EmailTemplateEntity.Text))]
        public static partial void ApplyUpdate([MappingTarget] EmailTemplateEntity entity, UpdateTemplateEmailDto dto);
    }
}
