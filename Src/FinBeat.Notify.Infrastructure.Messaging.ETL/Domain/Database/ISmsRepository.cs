namespace FinBeat.Notify.Infrastructure.Messaging.ETL.Domain.Database;

using Models.Entities.Sms;

public interface ISmsRepository : IMessageRepositoryBase<SmsEntity>;
