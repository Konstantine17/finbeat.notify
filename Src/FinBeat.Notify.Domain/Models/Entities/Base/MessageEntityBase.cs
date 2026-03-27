using Utilities.Db.Common;

namespace FinBeat.Notify.Domain.Models.Entities.Base;

/// <summary>
/// Represents a base class for message
/// </summary>
public abstract class MessageEntityBase : IEntity<Guid>
{
    public Guid Id { get; set; }
    public string? Reference { get; set; }
    public string? ExternalClientId { get; set; }
    public Guid? ClientId { get; set; }
    public string Message { get; set; } = null!;
    public DateTimeOffset CreatedAt { get; set; }
}
