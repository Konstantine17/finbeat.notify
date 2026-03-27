namespace FinBeat.Notify.Domain.Models.Entities.Push;

using Base;

// <summary>
// Represents history of processed through API push messages.
// </summary>
public class PushMessageEntity : MessageEntityBase
{
    public string From { get; set; } = null!;
    public string To { get; set; } = null!;
}
