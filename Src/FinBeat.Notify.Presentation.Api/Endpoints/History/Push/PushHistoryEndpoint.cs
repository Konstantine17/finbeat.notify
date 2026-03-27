using System.Security.Claims;
using FinBeat.Notify.Domain.Utilities;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Utilities.Db.Abstractions.Models;
using Utilities.Db.Common.Models;

namespace FinBeat.Notify.Presentation.Api.Endpoints.History.Push;

using Domain.Models.Dto.History;
using Domain.Models.Intermediate.Requests;
using Utilities;

internal static partial class PushHistoryEndpoint
{
    public static IEndpointRouteBuilder MapPushHistoryEndpoint(this IEndpointRouteBuilder builder)
    {
        var group = builder.MapGroup("push");
        group.MapGet(string.Empty, GetPushHistoryHandler)
            .WithName("GetPushHistory")
            .WithSummary("Get Push history")
            .WithTags("Message History")
            .ProducesProblem(StatusCodes.Status400BadRequest)
            .ProducesProblem(StatusCodes.Status500InternalServerError)
            .AddValidationFilter();
        return builder;
    }
    
    private static async ValueTask<Results<Ok<EntityBatch<PushHistoryResponse>>, ProblemHttpResult>> GetPushHistoryHandler(
        [FromServices] IMediator mediator,
        [FromServices] IActivitySourceFactory activitySourceFactory,
        [AsParameters] PaginationPushMessageQuery paginationQuery,
        CancellationToken cancellationToken
    )
    {
        try
        {
            var activitySource = activitySourceFactory.Create(PresentationLayer.Name);
            using var activity = activitySource.StartActivity(ActivityKind.Client);
            activity?.SetTag("user", Guid.Empty.ToString());

            var pagination = new Pagination(
                paginationQuery.PageSize ?? 10,
                paginationQuery.Page ?? 1,
                paginationQuery.IncludeCount ?? false
            );

            var queryExpr = MessageHistoryQueryBuilder.BuildPushQuery(paginationQuery);

            return TypedResults.Ok(
                await mediator.Send(
                    new HistoryPushRequest(queryExpr, pagination),
                    cancellationToken
                )
            );
        }
        catch (Exception ex)
        {
            return TypedResults.Problem(ex.Message, statusCode: StatusCodes.Status500InternalServerError);
        }
    }
}
