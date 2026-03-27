using Utilities.Db.EntityFrameworkCore.NpgSql.Repositories;

namespace FinBeat.Notify.Persistence.Repositories;

using Contexts;
using Domain.Database.Repositories;
using Domain.Models.Entities.Push;

internal sealed class PushMessageRepository(NotifyContext ctx)
    : RepositoryBase<Guid, PushMessageEntity>(ctx), IPushMessageRepository;
