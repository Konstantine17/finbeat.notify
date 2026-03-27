namespace FinBeat.Notify.Infrastructure.Messaging.ETL.Domain.Models.Entities.Email;

public class EmailAttachEntity
{
    public long Id { get; set; }
    public long NotifyId { get; set; }

    public string AttachFileName { get; set; } = null!;
    public byte[] AttachFileContent { get; set; } = null!;

    public DateTime Dt { get; set; }
}
