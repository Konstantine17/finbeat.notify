using System.Linq.Expressions;
using System.Security.Claims;
using LinqKit;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Utilities.Db.Abstractions.Models;
using Utilities.Db.Common.Models;

namespace FinBeat.Notify.Presentation.Api.Endpoints.Templates.Email.History.Handlers;

using Domain.Database.Repositories;
using Domain.Models.Dto.Templates.Email.History;
using Domain.Models.Entities.Email;
using Utilities;

internal static partial class GetTemplateHistoryList
{
    /// <summary>
    /// Get a list of email template history entries with optional filters.
    /// </summary>
    internal static async ValueTask<Ok<EntityBatch<TemplateEmailHistoryResultDto>>> GetTemplateHistoryListHandler(
        [FromServices] IEmailTemplateHistoryRepository repository,
        [FromServices] IActivitySourceFactory activitySourceFactory,
        [AsParameters] PaginationHistoryQuery paginationQuery,
        CancellationToken cancellationToken
        )
    {
        var activitySource = activitySourceFactory.Create(PresentationLayer.Name);
        using var activity = activitySource.StartActivity(ActivityKind.Client);
        activity?.SetTag("user", Guid.Empty.ToString());
        Expression<Func<EmailTemplateHistoryEntity, bool>> queryExpr = x => true;

        if (!string.IsNullOrWhiteSpace(paginationQuery.TemplateIdFilter))
            queryExpr = queryExpr.And(x => x.TemplateId == paginationQuery.TemplateIdFilter);
        if (!string.IsNullOrWhiteSpace(paginationQuery.FromFilter))
            queryExpr = queryExpr.And(x => x.From == paginationQuery.FromFilter);
        if (!string.IsNullOrWhiteSpace(paginationQuery.OperationFilter))
            queryExpr = queryExpr.And(x => x.Operation.Equals(paginationQuery.OperationFilter, StringComparison.CurrentCultureIgnoreCase));

        var pagination = new Pagination(
            paginationQuery.PageSize ?? 10,
            paginationQuery.Page ?? 1,
            paginationQuery.IncludeCount ?? false
        );

        var list = await repository.ListValueAsync(queryExpr, pagination, cancellationToken);
        activity?.SetStatus(ActivityStatusCode.Ok);
        return TypedResults.Ok(Mapper.ToDtoBatch(list));
    }

    [Mapper, ExcludeFromCodeCoverage]
    internal static partial class Mapper
    {
        [MapProperty(nameof(EmailTemplateHistoryEntity.Text), nameof(TemplateEmailHistoryResultDto.Body))]
        [MapperIgnoreSource(nameof(EmailTemplateHistoryEntity.TemplateIdNormalized))]
        public static partial TemplateEmailHistoryResultDto ToDto(EmailTemplateHistoryEntity entity);

        public static partial EntityBatch<TemplateEmailHistoryResultDto> ToDtoBatch(
            EntityBatch<EmailTemplateHistoryEntity> batch);
    }
}
