namespace FinBeat.Notify.Infrastructure.Messaging.ETL.Domain.Models.Entities;

public class ExternalIdEntity
{
    public string ExternalId { get; set; } = string.Empty;
    public long InternalId { get; set; }
    public string Type { get; set; } = string.Empty;
}
