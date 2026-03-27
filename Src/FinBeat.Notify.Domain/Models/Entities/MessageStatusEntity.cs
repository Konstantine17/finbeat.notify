using Utilities.Db.Common;

namespace FinBeat.Notify.Domain.Models.Entities;

using Events;

/// <summary>
/// Represents the status of a message in the notification service.
/// </summary>
public class MessageStatusEntity : IEntity<Guid>
{
    /// <summary>
    /// Gets or sets the unique identifier for the message status entity.
    /// </summary>
    public Guid Id { get; set; }

    /// <summary>
    /// Reference id, if applicable. This can be used to track the message in the sender's system.
    /// </summary>
    public string? Reference { get; set; }
    
    /// <summary>
    /// External client identifier, if applicable.
    /// </summary>
    public string? ExternalClientId { get; set; }

    /// <summary>
    /// Gets or sets the unique identifier of the client associated with the message.
    /// </summary>
    public Guid? ClientId { get; set; }

    /// <summary>
    /// Gets or sets the type of the message.
    /// </summary>
    public string MessageType { get; set; } = null!;

    /// <summary>
    /// Gets or sets the unique identifier of the message.
    /// </summary>
    public Guid MessageId { get; set; }

    /// <summary>
    /// Gets or sets the status of the message.
    /// </summary>
    public NotifyStatus Status { get; set; }
    
    public string? ErrorMessage { get; set; }

    /// <summary>
    /// Gets or sets the timestamp when the message status entity was created.
    /// </summary>
    public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;
}
