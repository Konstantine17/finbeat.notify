using Utilities.Db.Abstractions.Repositories;

namespace FinBeat.Notify.Domain.Database.Repositories;

using Models.Entities.Sms;

public interface ISmsMessageRepository : IRepositoryBase<Guid, SmsMessageEntity>;
