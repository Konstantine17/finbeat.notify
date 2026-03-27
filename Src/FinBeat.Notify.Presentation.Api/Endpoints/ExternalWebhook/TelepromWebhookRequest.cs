namespace FinBeat.Notify.Presentation.Api.Endpoints.ExternalWebhook;
public record TelepromWebhookRequest
{
    public string identificador { get; init; }
    public string resultado { get; init; }
}
