using System.Security.Claims;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;

namespace FinBeat.Notify.Presentation.Api.Endpoints.Messaging.Push;

using FinBeat.Notify.Domain.Models.Dto.Messaging;
using Domain.Models.Intermediate.Commands;
using Domain.Models.Intermediate.Requests;
using Events;
using Utilities;
using HandlerResult = Results<ProblemHttpResult, ValidationProblem, Ok<FinBeat.Notify.Domain.Models.Dto.Messaging.PublishResult>>;

public static class SendPushEndpoint
{
    public static IEndpointRouteBuilder MapSendPushEndpoints(this IEndpointRouteBuilder builder)
    {
        builder.MapPost("/send/push/template", SendPushHandler)
            .AddValidationFilter()
            .WithOpenApi()
            .WithName("sendPush")
            .WithTags("Message Send");
        return builder;
    }

    /// <summary>
    /// Sends a push notification message.
    /// </summary>
    internal static async ValueTask<HandlerResult> SendPushHandler(
        [FromBody] PushRequestDto message,
        [FromServices] IMediator mediator,
        [FromServices] IActivitySourceFactory activitySourceFactory,
        CancellationToken cancellationToken
    )
    {
        var activitySource = activitySourceFactory.Create(PresentationLayer.Name);
        using var activity = activitySource.StartActivity(nameof(SendPushHandler), ActivityKind.Client);

        activity?.SetTag("reference", message.Reference);

        var clientId = Guid.Empty;

        var requestResult = await mediator.Send(
            new TemplatePushMessageRequest(message, clientId),
            cancellationToken
        );

        var addStatusCommand = new AddStatusCommand
        {
            MessageType = MessageType.PushNotification,
            ClientId = clientId,
            Reference = message.Reference,
            ExternalClientId = message.ClientId,
        };

        return await requestResult.Match<ValueTask<HandlerResult>>(
            async result =>
            {
                await mediator.Send(new AddPushMessageToHistoryCommand(result, message.ClientId), cancellationToken);
                addStatusCommand.MessageId = result.Id;
                addStatusCommand.Status = NotifyStatus.New;
                await mediator.Send(addStatusCommand, cancellationToken);
                return TypedResults.Ok(new PublishResult(result.Id));
            },
            async problem =>
            {
                addStatusCommand.MessageId = problem.MessageId;
                addStatusCommand.Status = NotifyStatus.Failed;
                addStatusCommand.Description = problem.Problem.Detail;
                await mediator.Send(addStatusCommand, cancellationToken);
                activity?.SetStatus(ActivityStatusCode.Error);
                return TypedResults.Problem(problem.Problem);
            });
    }
}
