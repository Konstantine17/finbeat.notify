using Utilities.Db.Abstractions.Repositories;

namespace FinBeat.Notify.Domain.Database.Repositories;
using Models.Entities;

public interface IMessageStatusRepository : IRepositoryBase<Guid, MessageStatusEntity>
{
    ValueTask<MessageStatusEntity?> FindByMessageIdAsync(Guid id, CancellationToken cancellationToken = default);
}
