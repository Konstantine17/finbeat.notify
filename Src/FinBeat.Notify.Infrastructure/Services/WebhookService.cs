using System.Net.Http.Json;
using Utilities.Diagnostics;

namespace FinBeat.Notify.Infrastructure.Services;

using Domain.Database.Repositories;
using Domain.Services;

internal sealed class WebhookService(
    IActivitySourceFactory activitySourceFactory,
    ICallbackRepository repository,
    IHttpClientFactory clientFactory
    ) : IWebhookService
{
    public async ValueTask<bool> SendCallbackAsync(Guid clientId, NotifyResult result, CancellationToken cancellationToken = default)
    {
        var activitySource = activitySourceFactory.Create(InfrastructureLayer.Name);
        using var activity = activitySource.StartActivity(ActivityKind.Internal);
        activity?.SetTag("user", clientId.ToString());
        var client = clientFactory.CreateClient();
        var callback = await repository.FindByClientIdAsync(clientId, cancellationToken);
        if (callback is null)
        {
            activity?.SetStatus(ActivityStatusCode.Error, "Callback not found");
            return false;
        }

        activity?.SetTag("callback.id", callback.Id.ToString());
        var response = await client.PostAsJsonAsync(callback.CallbackUrl, result, cancellationToken);
        activity?.SetTag("callback.response.status", Enum.GetName(response.StatusCode));
        if (!response.IsSuccessStatusCode)
        {
            activity?.SetStatus(ActivityStatusCode.Error, $"Failed to send callback");
            return false;
        }

        activity?.SetStatus(ActivityStatusCode.Ok);
        return true;
    }
}
