using Confluent.Kafka;
using FinBeat.Notify.Domain.Database.Repositories;
using FinBeat.Notify.Domain.Models.Dto.Messaging;
using FinBeat.Notify.Domain.Models.Entities;
using FinBeat.Notify.Domain.Models.Intermediate.Commands;
using FinBeat.Notify.Domain.Models.Intermediate.Requests;
using FinBeat.Notify.Events;
using FinBeat.Notify.Presentation.Api.Utilities;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR.Protocol;

namespace FinBeat.Notify.Presentation.Api.Endpoints.ExternalWebhook;


public static class TelepromCallbackEndpoint
{
    public static IEndpointRouteBuilder MapTelepromCallbackEndpoints(this IEndpointRouteBuilder builder)
    {
        builder.MapPost("/webhooks/sms/teleprom", TelepromCallbackHandler)
            .AddValidationFilter()
            .WithOpenApi()
            .WithName("telepromCallback")
            .WithTags("Teleprom Callback Hendler");

        return builder;
    }

    /// <summary>
    /// Sends an SMS message using a template.
    /// </summary>
    internal static async Task TelepromCallbackHandler(
        HttpContext ctx,
        [FromBody] TelepromWebhookRequest message,
        [FromServices] IMessageStatusRepository repository,
        CancellationToken cancellationToken
    )
    {
        var messageId = Guid.Parse(message.identificador);

        var statuses = await repository
            .ListAllValueAsync(x => x.MessageId == messageId, cancellationToken);

        if (statuses.AllRecordsCount == 0)
            return;

        var currentMessage = statuses.Records.First();

        await repository.InsertValueAsync(new MessageStatusEntity
        {
            MessageId = currentMessage.Id,
            Status = message.resultado == "Envio_Exitoso" ? NotifyStatus.Sent : NotifyStatus.Failed,
            ErrorMessage = currentMessage.ErrorMessage,
            ClientId = currentMessage.ClientId,
            Reference = currentMessage.Reference,
            MessageType = currentMessage.MessageType,
            CreatedAt = DateTimeOffset.UtcNow
        }, cancellationToken);
    }
}


