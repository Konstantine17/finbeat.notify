using System.Security.Claims;
using FinBeat.Notify.Domain.Models.Intermediate.Requests;
using FinBeat.Notify.Domain.Utilities;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Utilities.Db.Abstractions.Models;
using Utilities.Db.Common.Models;

namespace FinBeat.Notify.Presentation.Api.Endpoints.History.Email;

using Domain.Models.Dto.History;
using Utilities;

internal static partial class EmailHistoryEndpoint
{
    public static IEndpointRouteBuilder MapEmailHistoryEndpoint(this IEndpointRouteBuilder builder)
    {
        var group = builder.MapGroup("email");

        group.MapGet(string.Empty, GetEmailHistoryHandler)
            .WithName("GetEmailHistory")
            .WithSummary("Get email history")
            .WithTags("Message History")
            .ProducesProblem(StatusCodes.Status400BadRequest)
            .ProducesProblem(StatusCodes.Status500InternalServerError)
            .AddValidationFilter();

        return builder;
    }

    private static async Task<Results<Ok<EntityBatch<EmailHistoryResponse>>, ProblemHttpResult>> GetEmailHistoryHandler(
        [FromServices] IMediator mediator,
        [FromServices] IActivitySourceFactory activitySourceFactory,
        [AsParameters] PaginationEmailMessageQuery paginationQuery,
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

            var queryExpr = MessageHistoryQueryBuilder.BuildEmailQuery(paginationQuery);

            return TypedResults.Ok(
                await mediator.Send(
                    new HistoryEmailRequest(queryExpr, pagination),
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
