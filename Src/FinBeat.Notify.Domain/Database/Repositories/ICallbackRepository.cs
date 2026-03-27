using Utilities.Db.Abstractions.Repositories;

namespace FinBeat.Notify.Domain.Database.Repositories;

using Models.Entities;

public interface ICallbackRepository : IRepositoryBase<Guid, CallbackEntity>
{
    ValueTask<CallbackEntity?> FindByClientIdAsync(Guid clientId, CancellationToken cancellationToken = default);
}
