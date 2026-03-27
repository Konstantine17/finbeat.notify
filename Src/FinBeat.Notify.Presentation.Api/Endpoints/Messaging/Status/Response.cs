namespace FinBeat.Notify.Presentation.Api.Endpoints.Messaging.Status;

using Events;

/// <summary>
/// Represents the response for a message status request.
/// </summary>
public record Response
{
    /// <summary>
    /// Unique identifier for the message.
    /// </summary>
    /// <example>B9AC3A06-A268-49D8-B27B-BEF0F750B4DE</example>
    public Guid MessageId { get; init; }

    /// <summary>
    /// Identifier in the caller system
    /// </summary>
    /// <example>any-string</example>
    public string? Reference { get; init; }

    /// <summary>
    /// External client identifier
    /// </summary>
    /// <example>321</example>
    public string? ClientId { get; init; }

    /// <summary>
    /// Status of the message in the Notify system.
    /// </summary>
    /// <example>3</example>
    public NotifyStatus Status { get; init; }

    /// <summary>
    /// Type of the message, e.g., "email", "sms", etc.
    /// </summary>
    /// <example>sms</example>
    public string MessageType { get; init; } = null!;

    /// <summary>
    /// Human-readable description of the message status.
    /// </summary>
    /// <example>Delivered</example>
    public string StatusDescription => Status switch
    {
        NotifyStatus.Delivered => "Delivered",
        NotifyStatus.Sent => "Sent",
        NotifyStatus.Failed => "Failed",
        NotifyStatus.Pending => "Pending",
        NotifyStatus.New => "New",
        NotifyStatus.Cancelled => "Cancelled",
        _ => "Unknown"
    };

    /// <summary>
    /// Error message if the status is Failed.
    /// </summary>
    public string? ErrorMessage { get; init; }

    /// <summary>
    /// Timestamp when the status was last updated.
    /// </summary>
    public DateTimeOffset StatusTimestamp { get; init; }
}
