namespace FinBeat.Notify.Domain.Models.Dto.Messaging;

public interface IMessageBase
{
    public string? Reference { get; set; }
    public string? ClientId { get; set; }
}
