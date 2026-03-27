namespace FinBeat.Notify.Domain.Models.Dto.WebHooks;

using Events;

public class WebHookResult
{
    public Guid Id { get; set; }
    public string Reference { get; set; } = string.Empty;
    public NotifyStatus Status { get; set; }
    public string? ErrorMessage { get; set; }
}
