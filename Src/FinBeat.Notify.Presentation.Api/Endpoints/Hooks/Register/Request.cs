namespace FinBeat.Notify.Presentation.Api.Endpoints.WebHook;

/// <summary>
/// Represents a request to create a webhook subscription.
/// </summary>
public class Request
{
    /// <summary>
    /// The URL to which the webhook will send notifications.
    /// </summary>
    /// <example>https://service.finbeat.tech/api/notifyCallback</example>
    public required string CallbackUrl { get; set; }
    
    /// <summary>
    /// Description of the webhook subscription.
    /// </summary>
    /// <example>Service's callback</example>
    public required string Description { get; set; }
    public required Guid ClientId { get; set; }
}
