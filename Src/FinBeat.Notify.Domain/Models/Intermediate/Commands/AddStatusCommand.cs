namespace FinBeat.Notify.Domain.Models.Intermediate.Commands;

using Events;

public sealed record AddStatusCommand : ICommand
{
    public Guid MessageId { get; set; }
    public NotifyStatus Status { get; set; }
    public string? Description { get; set; }
    public Guid? ClientId { get; set; }
    public string? Reference { get; set; }
    public string? ExternalClientId { get; set; }
    public required MessageType MessageType { get; set; }
}
