using Utilities.Db.EntityFrameworkCore.NpgSql.Repositories;

namespace FinBeat.Notify.Persistence.Repositories;

using Domain.Database.Repositories;
using Domain.Models.Entities;
using Contexts;

internal sealed class TemplateVariableRepository(NotifyContext ctx) 
    : RepositoryBase<Guid, TemplateVariableEntity>(ctx),
        ITemplateVariableRepository;
