namespace FinBeat.Notify.Infrastructure.Messaging.ETL.Domain.Models.Entities.Push;

public class PushStatusEntity : IMessageEntityStatus
{
    public long Id { get; set; }
    public long NotifyId { get; set; }
    public string Status { get; set; } = null!;
    public DateTime Dt { get; set; }
    public string? StatusDesc { get; set; }

    public virtual PushEntity Message { get; set; } = null!;
}
