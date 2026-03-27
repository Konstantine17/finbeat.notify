namespace FinBeat.Notify.Infrastructure.Messaging.ETL.Domain.Models.Entities.Sms;

public class SmsTypeEntity
{
    public long Id { get; set; }
    public string Code { get; set; }
    public string Sender { get; set; }
    public string Dsc { get; set; }
    public string Via { get; set; }
}
