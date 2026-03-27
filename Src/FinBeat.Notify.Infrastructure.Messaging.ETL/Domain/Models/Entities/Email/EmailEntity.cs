using System.ComponentModel.DataAnnotations.Schema;

namespace FinBeat.Notify.Infrastructure.Messaging.ETL.Domain.Models.Entities.Email;

public class EmailEntity: IMessageEntity
{
    public long Id { get; set; }
    public string Subject { get; set; } = null!;
    public string? Message { get; set; } = null!;
    public string Sender { get; set; } = null!;
    [Column("Recepient")]
    public string Recipient { get; set; } = null!;
    public string Status { get; set; } = null!;
    public DateTime StatusDt { get; set; }
    public DateTime? Dt { get; set; }
    public DateTime? SendDt { get; set; }
    public bool? FlgWithAttach { get; set; }
    public string? Bcc { get; set; }
    public bool? IsHtml { get; set; }
    
    public long? ChannelTypeId { get; set; }
    public string? TemplateId { get; set; }
    public long? ClientId { get; set; }
    public long? OrderId { get; set; }
    public int? Language { get; set; }
}
