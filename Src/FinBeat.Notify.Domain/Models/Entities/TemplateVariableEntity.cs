using Utilities.Db.Common;

namespace FinBeat.Notify.Domain.Models.Entities;

/// <summary>
/// Represents history of variable values used in message templates.
/// </summary>
public class TemplateVariableEntity : IEntity<Guid>
{
    public Guid Id { get; set; }
    public Guid MessageId { get; set; }
    public string Key { get; set; } = null!;
    public string Value { get; set; } = null!;
}
