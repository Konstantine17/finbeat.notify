using System.Linq.Expressions;
using FinBeat.Notify.Domain.Utilities;
using FinBeat.Notify.Events;
using LinqKit;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Utilities.Db.Abstractions.Models;
using Utilities.Db.Common.Models;

namespace FinBeat.Notify.Presentation.Api.Endpoints.Messaging.Status.ByClientId;

using Domain.Database.Repositories;
using Domain.Models.Entities;

public static partial class GetByClientIdEndpoint
{
    public static IEndpointRouteBuilder MapGetByClientIdEndpoint(this IEndpointRouteBuilder builder)
    {
        builder.MapGet(string.Empty, GetStatusHandler)
            .WithOpenApi()
            .WithName("getMessagesStatusById")
            .WithTags("Message Status");
        return builder;
    }

    /// <summary>
    /// Query message statuses
    /// </summary>
    internal static async Task<Results<Ok<EntityBatch<Response>>, ProblemHttpResult>> GetStatusHandler(
        HttpContext ctx,
        [AsParameters] PaginationQuery paginationQuery,
        CancellationToken cancellationToken,
        [FromServices] IMessageStatusRepository repository,
        [FromServices] ISmsMessageRepository messageRepository,
        [FromServices] IEmailMessageRepository emailRepository,
        [FromServices] IPushMessageRepository pushRepository,
        [FromServices] ISmsTemplateRepository smsTemplateRepository,
        [FromServices] IEmailTemplateRepository emailTemplateRepository,
        [FromServices] IPushTemplateRepository pushTemplateRepository
    )
    {
        Expression<Func<MessageStatusEntity, bool>> queryExpr = x => true;

        if (!string.IsNullOrWhiteSpace(paginationQuery.MessageType))
        {
            var filter = paginationQuery.MessageType.Trim();
            queryExpr = queryExpr.And(q => q.MessageType == filter);
        }

        if (!string.IsNullOrWhiteSpace(paginationQuery.ClientId))
        {
            var filter = paginationQuery.ClientId.Trim();
            queryExpr = queryExpr.And(q => q.ExternalClientId == filter);
        }

        if (paginationQuery.Status != null)
            queryExpr = queryExpr.And(q => q.Status == paginationQuery.Status);

        if (paginationQuery.Page < 1)
        {
            return TypedResults.Problem(new ProblemDetails
            {
                Title = "Invalid page number",
                Status = StatusCodes.Status400BadRequest,
                Detail = "Page number must be greater than or equal to 1"
            });
        }

        if (paginationQuery.PageSize <= 0)
        {
            return TypedResults.Problem(new ProblemDetails
            {
                Title = "Invalid page size",
                Status = StatusCodes.Status400BadRequest,
                Detail = "Page size must be greater than 0"
            });
        }

        var statuses = await repository
            .ListValueAsync(
                queryExpr,
                new Pagination(paginationQuery.PageSize ?? 10, paginationQuery.Page ?? 1, paginationQuery.IncludeCount ?? false),
                cancellationToken
            );

        if (statuses.AllRecordsCount == 0)
        {
            return TypedResults.Problem(new ProblemDetails
            {
                Title = "Messages not found",
                Status = StatusCodes.Status404NotFound,
            });
        }

        var messages = new EntityBatch<Response>
        {
            AllPageCount = statuses.AllPageCount,
            AllRecordsCount = statuses.AllRecordsCount,
            CurrentPageNumber = statuses.CurrentPageNumber,
            PageSize = statuses.PageSize,
            Records = []
        };

        return TypedResults.Ok(messages);
    }

    [ExcludeFromCodeCoverage, Mapper]
    private static partial class Mapper
    {
        [MapProperty(nameof(MessageStatusEntity.CreatedAt), nameof(Response.StatusTimestamp))]
        [MapProperty(nameof(MessageStatusEntity.ExternalClientId), nameof(Response.ClientId))]
        [MapperIgnoreSource(nameof(MessageStatusEntity.Id))]
        [MapperIgnoreSource(nameof(MessageStatusEntity.ClientId))]
        public static partial Response ToResponse(MessageStatusEntity entity);
    }
}
