using System.Linq.Expressions;
using System.Security.Claims;
using LinqKit;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Utilities.Db.Abstractions.Models;
using Utilities.Db.Common.Models;

namespace FinBeat.Notify.Presentation.Api.Endpoints.Templates.Email.Handlers;

using Domain.Database.Repositories;
using Domain.Models.Dto.Templates.Email;
using Domain.Models.Entities.Email;
using Utilities;

internal partial class GetTemplateList
{
    /// <summary>
    /// Retrieve paginated list of email templates.
    /// </summary>
    internal static async ValueTask<Ok<EntityBatch<TemplateEmailResultDto>>> GetTemplateListHandler(
        [FromServices] IEmailTemplateRepository templateRepository,
        [FromServices] IActivitySourceFactory activitySourceFactory,
        [AsParameters] PaginationQuery paginationQuery,
        CancellationToken cancellationToken
    )
    {
        var activitySource = activitySourceFactory.Create(PresentationLayer.Name);
        using var activity = activitySource.StartActivity(ActivityKind.Client);
        activity?.SetTag("user", Guid.Empty.ToString());
        var pagination = new Pagination(
            paginationQuery.PageSize ?? 10,
            paginationQuery.Page ?? 1,
            paginationQuery.IncludeCount ?? false
        );

        Expression<Func<EmailTemplateEntity, bool>> queryExpr = x => true;

        if (!string.IsNullOrWhiteSpace(paginationQuery?.FromFilter))
        {
            var fromFilter = paginationQuery.FromFilter.Trim();

            switch (fromFilter.Length)
            {
                case 0:
                    break;
                case < 3:
                    queryExpr = queryExpr.And(q => q.From == fromFilter);
                    break;
                default:
                    queryExpr = queryExpr.And(q => q.From.Contains(fromFilter));
                    break;
            }
        }

        if (!string.IsNullOrWhiteSpace(paginationQuery?.TemplateId))
        {
            var normalizedTemplateId = paginationQuery.TemplateId.Trim().ToUpperInvariant();
            switch (normalizedTemplateId.Length)
            {
                case 0:
                    // If the template ID is empty, we do not filter by it.
                    break;
                case < 3:
                    // If the template ID is too short, we can only check for exact matches or starts with.
                    queryExpr = queryExpr.And(q => q.TemplateIdNormalized == normalizedTemplateId);
                    break;
                default:
                    queryExpr = queryExpr.And(q => q.TemplateIdNormalized.Contains(normalizedTemplateId));
                    break;
            }
        }

        var result = await templateRepository
            .ListValueAsync(queryExpr, pagination, cancellationToken);
        return TypedResults.Ok(Mapper.ToDtoBatch(result));
    }

    [Mapper(RequiredMappingStrategy = RequiredMappingStrategy.None), ExcludeFromCodeCoverage]
    public static partial class Mapper
    {
        public static partial EntityBatch<TemplateEmailResultDto> ToDtoBatch(EntityBatch<EmailTemplateEntity> batch);

        [MapProperty(nameof(EmailTemplateEntity.Text), nameof(TemplateEmailResultDto.Body))]
        public static partial TemplateEmailResultDto ToDto(EmailTemplateEntity entity);
    }
}
