using System.Security.Claims;
using FinBeat.Notify.Domain.Models.Entities.Base;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;

namespace FinBeat.Notify.Presentation.Api.Endpoints.Messaging.Status.ByMessageId;

using Domain.Database.Repositories;
using Domain.Models.Entities;
using Domain.Utilities;
using Events;
using Utilities;

public record SetStatusRequest(
    NotifyStatus Status,
    MessageType MessageType,
    string? ErrorMessage = null
);

public static partial class SetStatusByMessageIdEndpoint
{
    public static IEndpointRouteBuilder MapSetStatusByMessageIdEndpoint(this IEndpointRouteBuilder builder)
    {
        builder.MapPost("{messageId:guid}", SetStatusHandler)
            .WithOpenApi()
            .WithName("setMessageStatusById")
            .WithTags("Message Status")
            .ProducesProblem(StatusCodes.Status404NotFound)
            .ProducesValidationProblem()
            .Produces(StatusCodes.Status204NoContent);
        return builder;
    }

    /// <summary>
    /// Sets the status of a message by its ID.
    /// </summary>
    /// <param name="messageId" example="972FA4CD-D1F7-4C03-ABAC-FA3FD7F2C530">The ID of the message to set the status for.</param>
    internal static async Task<Results<NoContent, ProblemHttpResult, ValidationProblem>> SetStatusHandler(
        [FromRoute] Guid messageId,
        [FromBody] SetStatusRequest request,
        [FromServices] IMessageStatusRepository statusRepository,
        [FromServices] ISmsMessageRepository smsRepository,
        [FromServices] IEmailMessageRepository emailRepository,
        [FromServices] IPushMessageRepository pushRepository,
        [FromServices] IActivitySourceFactory activitySourceFactory,
        CancellationToken cancellationToken
    )
    {
        var activitySource = activitySourceFactory.Create(PresentationLayer.Name);
        using var activity = activitySource.StartActivity(nameof(SetStatusHandler), ActivityKind.Client);
        activity?.SetTag("messageId", messageId);
        var clientId = Guid.Empty;

        MessageEntityBase? message = request.MessageType switch
        {
            MessageType.Email => await emailRepository.FindAsync(messageId, cancellationToken),
            MessageType.Sms => await smsRepository.FindAsync(messageId, cancellationToken),
            MessageType.PushNotification => await pushRepository.FindAsync(messageId, cancellationToken),
            _ => null
        };

        activity?.SetTag("messageType", request.MessageType.GetMessageTypeString());
        activity?.SetTag("clientId", clientId);
        activity?.SetTag("status", request.Status.ToString());
        if (message == null)
        {
            activity?.SetStatus(ActivityStatusCode.Error, "Message not found");
            return TypedResults.Problem(new ProblemDetails
            {
                Title = "Message not found",
                Detail = $"Message with ID '{messageId}' does not exist.",
                Status = StatusCodes.Status404NotFound,
            });
        }

        var statusEntity = Mapper.ToEntity(request, messageId, clientId, message.Reference, message.ExternalClientId);
        await statusRepository.InsertValueAsync(statusEntity, cancellationToken);
        activity?.SetStatus(ActivityStatusCode.Ok);
        return TypedResults.NoContent();
    }

    [ExcludeFromCodeCoverage, Mapper]
    internal static partial class Mapper
    {
        [MapValue(nameof(MessageStatusEntity.CreatedAt), Use = nameof(CreatedAt))]
        [MapProperty(nameof(SetStatusRequest.MessageType), nameof(MessageStatusEntity.MessageType),
            Use = nameof(GetMessageTypeString))]
        [MapperIgnoreTarget(nameof(MessageStatusEntity.Id))]
        public static partial MessageStatusEntity ToEntity(SetStatusRequest source, Guid messageId, Guid clientId,
            string? reference, string? externalClientId);

        private static DateTimeOffset CreatedAt() => DateTimeOffset.UtcNow;
        private static string GetMessageTypeString(MessageType type) => type.GetMessageTypeString();
    }
}
