namespace FinBeat.Notify.Infrastructure.Messaging.ETL.Domain.Models.Entities.Email;

public class EmailTemplateParametersEntity : IMessageEntityTemplateParameter
{
    public long Id { get; set; }
    public long MessageId { get; set; }
    public string Variable { get; set; } = null!;
    public string Value { get; set; } = null!;
}
