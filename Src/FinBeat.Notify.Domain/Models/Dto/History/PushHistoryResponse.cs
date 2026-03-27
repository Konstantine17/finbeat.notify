namespace FinBeat.Notify.Domain.Models.Dto.History;

public class PushHistoryResponse
{
    public Guid Id { get; set; }
    public string? Reference { get; set; }
    public string? ExternalClientId { get; set; }
    public Guid? ClientId { get; set; }
    public string Message { get; set; } = null!;
    public DateTimeOffset SendDate { get; set; }
    public string From { get; set; } = null!;
    public string To { get; set; } = null!;
}
