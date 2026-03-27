using System.Security.Claims;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http.HttpResults;

namespace FinBeat.Notify.Presentation.Api.Endpoints.Messaging.Email.Plain;

using HandlerResult = Results<ProblemHttpResult, ValidationProblem, Ok<FinBeat.Notify.Domain.Models.Dto.Messaging.PublishResult>>;

using Domain.Models.Intermediate.Commands;
using Domain.Models.Intermediate.Requests;
using FinBeat.Notify.Domain.Models.Dto.Messaging;
using Utilities;
using Events;

[PublicAPI]
internal static class SendPlainEmailEndpoint
{
	public static IEndpointRouteBuilder MapSendPlainEmailEndpoint(this IEndpointRouteBuilder builder)
	{
		builder.MapPost("/plain", SendEmailHandler)
			.AddValidationFilter()
			.WithOpenApi()
			.WithName("sendEmailPlain")
			.WithTags("Message Send");
		
		return builder;
	}
	
	/// <summary>
	/// Send a plain email message.
	/// </summary>
	/// 
	internal static async ValueTask<HandlerResult> SendEmailHandler(
		[FromBody] PlainEmailMessageDto message,
		[FromServices] IMediator mediator,
		[FromServices] IActivitySourceFactory activitySourceFactory,
		CancellationToken cancellationToken
	)
	{
		var activitySource = activitySourceFactory.Create(PresentationLayer.Name);
		using var activity = activitySource.StartActivity(nameof(SendEmailHandler), ActivityKind.Client);

		activity?.SetTag("reference", message.Reference);

		var clientId = Guid.Empty;

        var result = await mediator.Send(new PlainEmailMessageRequest(message, clientId), cancellationToken);
        await mediator.Send(new AddEmailMessageToHistoryCommand(result, message.ClientId), cancellationToken);
        await mediator.Send(new AddStatusCommand
        {
            MessageType = MessageType.Email,
            ClientId = clientId,
            Reference = message.Reference,
            ExternalClientId = message.ClientId,
            MessageId = result.Id,
            Status = NotifyStatus.New
        }, cancellationToken);
        activity?.SetStatus(ActivityStatusCode.Ok);
		return TypedResults.Ok(new PublishResult(result.Id));
	}
}
