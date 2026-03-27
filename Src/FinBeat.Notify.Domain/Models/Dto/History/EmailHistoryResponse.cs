namespace FinBeat.Notify.Domain.Models.Dto.History;

public sealed class EmailHistoryResponse
{
    public Guid Id { get; set; }
    public string? Reference { get; set; }
    public string? ExternalClientId { get; set; }
    public Guid? ClientId { get; set; }
    public string Message { get; set; } = null!;
    public DateTimeOffset SendDate { get; set; }
    public string From { get; set; } = null!;
    public string To { get; set; } = null!;
    public string Subject { get; set; } = null!;
    public List<string>? Bcc { get; set; }
    public bool IsBodyHtml { get; set; }
}
