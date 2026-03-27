using Utilities.Db.EntityFrameworkCore.NpgSql.Repositories;

namespace FinBeat.Notify.Persistence.Repositories;

using Contexts;
using Domain.Database.Repositories;
using Domain.Models.Entities.Sms;

internal sealed class SmsMessageRepository(NotifyContext ctx)
    : RepositoryBase<Guid, SmsMessageEntity>(ctx), ISmsMessageRepository;
