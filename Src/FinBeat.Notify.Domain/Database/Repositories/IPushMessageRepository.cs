using Utilities.Db.Abstractions.Repositories;

namespace FinBeat.Notify.Domain.Database.Repositories;

using Models.Entities.Push;

public interface IPushMessageRepository : IRepositoryBase<Guid, PushMessageEntity>;
