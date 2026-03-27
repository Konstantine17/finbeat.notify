using System.Security.Claims;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http.HttpResults;

namespace FinBeat.Notify.Presentation.Api.Endpoints.Messaging.Email.Template;

using HandlerResult = Results<ProblemHttpResult, ValidationProblem, Ok<FinBeat.Notify.Domain.Models.Dto.Messaging.PublishResult>>;
using Domain.Models.Intermediate.Commands;
using Domain.Models.Intermediate.Requests;
using FinBeat.Notify.Domain.Models.Dto.Messaging;
using Utilities;
using Events;

[PublicAPI]
internal static class SendTemplateEmailEndpoint
{
	public static IEndpointRouteBuilder MapSendTemplateEmailEndpoint(this IEndpointRouteBuilder builder)
	{
		builder.MapPost("/template", SendEmailTemplateHandler)
			.AddValidationFilter()
            .WithOpenApi()
            .WithName("sendEmailTemplate")
            .WithTags("Message Send");
		
		return builder;
	}

    /// <summary>
    /// Send an email using a template.
    /// </summary>
    internal static async ValueTask<HandlerResult> SendEmailTemplateHandler(
            [FromBody] TemplateEmailMessageDto message,
            [FromServices] IMediator mediator,
            [FromServices] IActivitySourceFactory activitySourceFactory,
            CancellationToken cancellationToken
        )
    {
        var activitySource = activitySourceFactory.Create(PresentationLayer.Name);
        using var activity = activitySource.StartActivity(nameof(SendEmailTemplateHandler), ActivityKind.Client);

        activity?.SetTag("reference", message.Reference);

        var clientId = Guid.Empty;

        var eventResult = await mediator.Send(
            new TemplateEmailMessageRequest(message, clientId),
            cancellationToken
        );

        var addStatusCommand = new AddStatusCommand
        {
            MessageType = MessageType.Email,
            ClientId = clientId,
            ExternalClientId = message.ClientId,
            Reference = message.Reference
        };

        return await eventResult.Match<ValueTask<HandlerResult>>(
            async result =>
            {
                await mediator.Send(new AddEmailMessageToHistoryCommand(result, message.ClientId), cancellationToken);
                addStatusCommand.MessageId = result.Id;
                addStatusCommand.Status = NotifyStatus.New;
                await mediator.Send(addStatusCommand, cancellationToken);
                activity?.SetStatus(ActivityStatusCode.Ok);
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
