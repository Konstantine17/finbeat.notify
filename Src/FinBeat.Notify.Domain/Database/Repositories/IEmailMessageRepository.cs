using Utilities.Db.Abstractions.Repositories;

namespace FinBeat.Notify.Domain.Database.Repositories;

using Models.Entities.Email;

public interface IEmailMessageRepository : IRepositoryBase<Guid, EmailMessageEntity>;
