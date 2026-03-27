using Utilities.Db.EntityFrameworkCore.NpgSql.Repositories;

namespace FinBeat.Notify.Persistence.Repositories;

using Contexts;
using Domain.Database.Repositories;
using Domain.Models.Entities.Email;

internal sealed class EmailMessageRepository(NotifyContext ctx)
    : RepositoryBase<Guid, EmailMessageEntity>(ctx), IEmailMessageRepository;
