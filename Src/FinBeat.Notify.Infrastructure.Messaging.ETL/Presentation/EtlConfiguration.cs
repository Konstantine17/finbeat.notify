namespace FinBeat.Notify.Infrastructure.Messaging.ETL.Presentation;

public class EtlConfiguration
{
    public static string SectionName => nameof(EtlConfiguration);
    public bool SmsEnabled { get; set; }
    public long? SmsChannelId { get; set; }
    public int? SmsBatchSize { get; set; } = 100;
    public int? SmsIntervalInSeconds { get; set; } = 10;

    public bool EmailEnabled { get; set; }
    public long? EmailChannelId { get; set; }
    public int? EmailBatchSize { get; set; } = 100;
    public int? EmailIntervalInSeconds { get; set; } = 10;

    public bool PushEnabled { get; set; }
    public long? PushChannelId { get; set; }
    public int? PushBatchSize { get; set; } = 100;
    public int? PushIntervalInSeconds { get; set; } = 10;
}
