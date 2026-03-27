using System.Security.Claims;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;

namespace FinBeat.Notify.Presentation.Api.Endpoints.Messaging.Sms;

using FinBeat.Notify.Domain.Models.Dto.Messaging;
using Domain.Models.Intermediate.Commands;
using Domain.Models.Intermediate.Requests;
using Events;
using Utilities;
using HandlerResult = Results<ProblemHttpResult, ValidationProblem, Ok<FinBeat.Notify.Domain.Models.Dto.Messaging.PublishResult>>;

public static class SendSmsEndpoint
{
    public static IEndpointRouteBuilder MapSendSmsEndpoints(this IEndpointRouteBuilder builder)
    {
        builder.MapPost("/send/sms/template", SendSmsHandler)
            .AddValidationFilter()
            .WithOpenApi()
            .WithName("sendSms")
            .WithTags("Message Send");

        return builder;
    }
    
    /// <summary>
    /// Sends an SMS message using a template.
    /// </summary>
    internal static async ValueTask<HandlerResult> SendSmsHandler(
        [FromBody] SmsRequestDto message,
        [FromServices] IMediator mediator,
        [FromServices] IActivitySourceFactory activitySourceFactory,
        CancellationToken cancellationToken
    )
    {
        var activitySource = activitySourceFactory.Create(PresentationLayer.Name);
        using var activity = activitySource.StartActivity(nameof(SendSmsHandler), ActivityKind.Client);

        activity?.SetTag("reference", message.Reference);

        var clientId = Guid.Empty;

        var requestResult = await mediator.Send(
            new TemplateSmsMessageRequest(message, clientId),
            cancellationToken
        );

        var addStatusCommand = new AddStatusCommand
        {
            MessageType = MessageType.Sms,
            ClientId = clientId,
            Reference = message.Reference,
            ExternalClientId = message.ClientId,
        };

        return await requestResult.Match<ValueTask<HandlerResult>>(
            async result =>
            {
                await mediator.Send(new AddSmsMessageToHistoryCommand(result, message.ClientId), cancellationToken);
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
