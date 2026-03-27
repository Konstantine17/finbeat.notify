using System.Linq.Expressions;
using LinqKit;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Utilities.Db.Abstractions.Models;
using Utilities.Db.Common.Models;

namespace FinBeat.Notify.Presentation.Api.Endpoints.Templates.Sms.History.Handlers;

using Domain.Database.Repositories;
using FinBeat.Notify.Domain.Models.Dto.Templates.Sms.History;
using FinBeat.Notify.Domain.Models.Entities.Sms;

internal static partial class GetTemplateHistoryList
{
    /// <summary>
    /// Get a list of sms template history entries with optional filters.
    /// </summary>
    internal static async ValueTask<Ok<EntityBatch<TemplateSmsHistoryResultDto>>> Handler(
        [FromServices] ISmsTemplateHistoryRepository repository,
        [AsParameters] PaginationHistoryQuery paginationQuery,
        CancellationToken cancellationToken
        )
    {
        Expression<Func<SmsTemplateHistoryEntity, bool>> queryExpr = x => true;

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
        [MapperIgnoreSource(nameof(SmsTemplateHistoryEntity.TemplateIdNormalized))]
        public static partial TemplateSmsHistoryResultDto ToDto(SmsTemplateHistoryEntity entity);

        public static partial EntityBatch<TemplateSmsHistoryResultDto> ToDtoBatch(
            EntityBatch<SmsTemplateHistoryEntity> batch);
    }
}
