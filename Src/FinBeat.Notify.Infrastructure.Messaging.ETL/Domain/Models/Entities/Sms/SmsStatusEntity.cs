namespace FinBeat.Notify.Infrastructure.Messaging.ETL.Domain.Models.Entities.Sms;

public class SmsStatusEntity : IMessageEntityStatus
{
    public long Id { get; set; }
    public long NotifyId { get; set; }
    public string Status { get; set; } = null!;
    public DateTime Dt { get; set; }
    public string? StatusDesc { get; set; }
}
