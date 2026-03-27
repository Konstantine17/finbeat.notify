namespace FinBeat.Notify.Infrastructure.Messaging.ETL.Domain.Database;

using Models.Entities.Push;

public interface IPushRepository : IMessageRepositoryBase<PushEntity>;
