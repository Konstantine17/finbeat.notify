namespace FinBeat.Notify.Infrastructure.Messaging.ETL.Domain.Models.Entities;

public interface IMessageEntity
{
    long Id { get; set; }
    string Status { get; set; }
    DateTime StatusDt { get; set; }
    DateTime? SendDt { get; set; }
    long? ChannelTypeId { get; set; }
}

public interface IMessageEntityStatus
{
    long NotifyId { get; set; }
    string Status { get; set; }
    DateTime Dt { get; set; }
    string? StatusDesc { get; set; }
}

public interface IMessageEntityTemplateParameter
{
    long Id { get; set; }
    long MessageId { get; set; }
    string Variable { get; set; }
    string Value { get; set; }
}
