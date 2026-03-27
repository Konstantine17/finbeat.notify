using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;

namespace FinBeat.Notify.Presentation.Api.Endpoints.Messaging.Status.ByMessageId;

using Domain.Database.Repositories;
using Domain.Models.Entities;

public static partial class GetByMessageIdEndpoint
{
    public static IEndpointRouteBuilder MapGetByMessageIdEndpoint(this IEndpointRouteBuilder builder)
    {
        builder.MapGet("{messageId:guid}", GetStatusHandler)
            .WithOpenApi()
            .WithName("getMessageStatusById")
            .WithTags("Message Status");
        return builder;
    }

    /// <summary>
    /// Retrieves the latest status of a message by its ID.
    /// </summary>
    /// <param name="messageId" example="972FA4CD-D1F7-4C03-ABAC-FA3FD7F2C530">The ID of the message to retrieve the status for.</param>
    internal static async Task<Results<Ok<Response>, ProblemHttpResult>> GetStatusHandler(
        HttpContext ctx,
        [FromRoute] Guid messageId,
        CancellationToken cancellationToken,
        [FromServices] IMessageStatusRepository repository
    )
    {
        var statuses = await repository
            .ListAllValueAsync(x => x.MessageId == messageId, cancellationToken);

        if (statuses.AllRecordsCount == 0)
        {
            return TypedResults.Problem(new ProblemDetails
            {
                Title = "Message not found",
                Detail = $"Message with ID '{messageId}' does not exist.",
                Status = StatusCodes.Status404NotFound,
            });
        }

        var matchingStatus = statuses.Records
            .OrderByDescending(x => x.CreatedAt)
            .First();

        return TypedResults.Ok(Mapper.ToResponse(matchingStatus));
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
