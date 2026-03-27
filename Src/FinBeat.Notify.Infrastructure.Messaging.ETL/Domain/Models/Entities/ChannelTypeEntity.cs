namespace FinBeat.Notify.Infrastructure.Messaging.ETL.Domain.Models.Entities;

public class ChannelTypeEntity
{
    public long Id { get; set; }
    public string DispatcherId { get; set; } = null!;
    public string CommunicationChannel { get; set; } = null!;
    public long? FallbackId { get; set; }
    public int? MaxSequencedFails { get; set; }
}
