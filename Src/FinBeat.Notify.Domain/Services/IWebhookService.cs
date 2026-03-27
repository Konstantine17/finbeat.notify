namespace FinBeat.Notify.Domain.Services;

using Events;

public record NotifyResult(Guid Id, NotifyStatus Status, string? Reference = null, string? ClientId = null, string? Message = null);

public interface IWebhookService
{
    ValueTask<bool> SendCallbackAsync(Guid clientId, NotifyResult result,
        CancellationToken cancellationToken = default);
}
