using Utilities.Db.Common;

namespace FinBeat.Notify.Domain.Models.Entities;

public class CallbackEntity : IEntity<Guid>
{
    public Guid Id { get; set; }
    public Guid ClientId { get; set; }
    public string CallbackUrl { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
}
