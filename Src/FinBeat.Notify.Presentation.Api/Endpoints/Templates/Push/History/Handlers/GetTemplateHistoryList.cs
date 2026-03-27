using System.Linq.Expressions;
using LinqKit;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Utilities.Db.Abstractions.Models;
using Utilities.Db.Common.Models;

namespace FinBeat.Notify.Presentation.Api.Endpoints.Templates.Push.History.Handlers;

using Domain.Database.Repositories;
using FinBeat.Notify.Domain.Models.Dto.Templates.Push.History;
using FinBeat.Notify.Domain.Models.Entities.Push;

internal static partial class GetTemplateHistoryList
{
    /// <summary>
    /// Get a list of push template history entries with optional filters.
    /// </summary>
    internal static async ValueTask<Ok<EntityBatch<TemplatePushHistoryResultDto>>> Handler(
        [FromServices] IPushTemplateHistoryRepository repository,
        [AsParameters] PaginationHistoryQuery paginationQuery,
        CancellationToken cancellationToken
        )
    {
        Expression<Func<PushTemplateHistoryEntity, bool>> queryExpr = x => true;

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
        return TypedResults.Ok(Mapper.ToDtoBatch(list));
    }

    [Mapper, ExcludeFromCodeCoverage]
    internal static partial class Mapper
    {
        [MapProperty(nameof(PushTemplateHistoryEntity.Text), nameof(TemplatePushHistoryResultDto.Body))]
        [MapperIgnoreSource(nameof(PushTemplateHistoryEntity.TemplateIdNormalized))]
        public static partial TemplatePushHistoryResultDto ToDto(PushTemplateHistoryEntity entity);

        public static partial EntityBatch<TemplatePushHistoryResultDto> ToDtoBatch(
            EntityBatch<PushTemplateHistoryEntity> batch);
    }
}
