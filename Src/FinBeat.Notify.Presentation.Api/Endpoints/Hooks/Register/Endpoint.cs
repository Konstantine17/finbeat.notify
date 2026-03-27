using System.Security.Claims;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;

namespace FinBeat.Notify.Presentation.Api.Endpoints.WebHook;

using Domain.Database.Repositories;
using Domain.Models.Entities;
using Utilities;

public static partial class CallbackEndpoints
{
    public static IEndpointRouteBuilder MapCallbackEndpoints(this IEndpointRouteBuilder builder)
    {
        var group = builder.MapGroup("webhook");

        group.MapPost("/register", RegisterExternalCallbackHandler)
            .WithName("externalCallbackRegister")
            .WithTags("Status Webhooks")
            .WithDescription("Registers a callback URL from an external service to receive notifications.")
            .AddValidationFilter();

        return builder;
    }

    /// <summary>
    /// Registers callback from external services.
    /// </summary>
    private static async ValueTask<Results<NoContent, ValidationProblem>> RegisterExternalCallbackHandler(
        [FromServices] ICallbackRepository repository,
        [FromBody] Request request,
        CancellationToken cancellationToken
    )
    {
        var existingCallback = await repository.FindByClientIdAsync(request.ClientId, cancellationToken);
        if (existingCallback != null)
        {
            Mapper.UpdateEntity(existingCallback, request);
            await repository.UpdateValueAsync(existingCallback, cancellationToken);
        }
        else
        {
            await repository.InsertValueAsync(Mapper.ToEntity(request, request.ClientId), cancellationToken);
        }

        return TypedResults.NoContent();
    }

    [Mapper(RequiredMappingStrategy = RequiredMappingStrategy.Source), ExcludeFromCodeCoverage]
    private static partial class Mapper
    {
        public static partial CallbackEntity ToEntity(Request request, Guid clientId);

        public static partial void UpdateEntity(
            [MappingTarget] CallbackEntity entity,
            Request request
        );
    }
}
