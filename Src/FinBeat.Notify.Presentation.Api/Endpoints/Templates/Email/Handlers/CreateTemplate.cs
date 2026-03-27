using System.Security.Claims;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using TemplateEmailResultDto = FinBeat.Notify.Domain.Models.Dto.Templates.Email.TemplateEmailResultDto;

namespace FinBeat.Notify.Presentation.Api.Endpoints.Templates.Email.Handlers;

using Domain.Database.Repositories;
using Domain.Models.Dto.Templates.Email;
using Domain.Models.Entities.Email;
using Utilities;

using HandlerResult = Results<Ok<TemplateEmailResultDto>, ProblemHttpResult, ValidationProblem>;

internal static partial class CreateTemplate
{
    /// <summary>
    /// Create new email template.
    /// </summary>
    internal static async ValueTask<HandlerResult> CreateTemplateHandler(
        [FromServices] IEmailTemplateRepository templateRepository,
        [FromServices] IActivitySourceFactory activitySourceFactory,
        [FromBody] TemplateEmailCreateDto template,
        CancellationToken cancellationToken
    )
    {
        var activitySource = activitySourceFactory.Create(PresentationLayer.Name);
        using var activity = activitySource.StartActivity(ActivityKind.Client);
        activity?.SetTag("user", Guid.Empty.ToString());
        activity?.SetTag("template.nameId", template.TemplateId);
        try
        {
            var isExists = await templateRepository.FindAsync(x => x.TemplateId == template.TemplateId, cancellationToken);
            if (isExists is not null)
            {
                activity?.SetStatus(ActivityStatusCode.Error, "Template already exists");
                return TypedResults.ValidationProblem(new Dictionary<string, string[]>
                {
                    { nameof(template.TemplateId), ["Template with this ID already exists."] }
                });
            }
            var createdEntity = await templateRepository.InsertValueAsync(Mapper.ToEntity(template), cancellationToken);
            activity?.SetTag("template.id", createdEntity.Id.ToString());
            activity?.SetStatus(ActivityStatusCode.Ok);
            return TypedResults.Ok(Mapper.ToDto(createdEntity));
        }
        catch (Exception ex)
        {
            activity?.SetStatus(ActivityStatusCode.Error, ex.Message);
            return TypedResults.Problem(
                title: "Failed to create email template",
                detail: ex.Message,
                statusCode: StatusCodes.Status500InternalServerError
            );
        }
    }

    [Mapper(RequiredMappingStrategy = RequiredMappingStrategy.None), ExcludeFromCodeCoverage]
    internal static partial class Mapper
    {
        [MapProperty(nameof(EmailTemplateEntity.Text), nameof(TemplateEmailResultDto.Body))]
        public static partial TemplateEmailResultDto ToDto(EmailTemplateEntity entity);

        [MapperIgnoreTarget(nameof(EmailTemplateEntity.Id))]
        [MapValue(nameof(EmailTemplateEntity.CreatedAt), Use = nameof(CurrentDate))]
        [MapProperty(nameof(TemplateEmailCreateDto.Body), nameof(EmailTemplateEntity.Text))]
        [MapProperty(nameof(TemplateEmailCreateDto.TemplateId),
            nameof(EmailTemplateEntity.TemplateIdNormalized),
            Use = nameof(NormalizedTemplateId))]
        public static partial EmailTemplateEntity ToEntity(TemplateEmailCreateDto dto);

        private static DateTimeOffset CurrentDate() => DateTimeOffset.UtcNow;

        private static string NormalizedTemplateId(string templateId) => templateId.ToUpperInvariant();
    }
}
