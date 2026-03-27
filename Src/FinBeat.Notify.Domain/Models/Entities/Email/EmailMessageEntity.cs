namespace FinBeat.Notify.Domain.Models.Entities.Email;

using Base;

// <summary>
// Represents history of processed through API email messages.
// </summary>
public class EmailMessageEntity : MessageEntityBase
{
    public string From { get; set; } = null!;
    public string To { get; set; } = null!;
    public string Subject { get; set; } = null!;
    public string? Bcc { get; set; }
    public bool IsBodyHtml { get; set; }
}
