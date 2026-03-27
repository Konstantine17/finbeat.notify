namespace FinBeat.Notify.Domain.Models.Entities.Sms;

using Base;

// <summary>
// Represents history of processed through API sms messages.
// </summary>
public class SmsMessageEntity : MessageEntityBase
{
    public string From { get; set; } = null!;
    public string To { get; set; } = null!;
}
