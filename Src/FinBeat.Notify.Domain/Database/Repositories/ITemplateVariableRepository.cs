using Utilities.Db.Abstractions.Repositories;

namespace FinBeat.Notify.Domain.Database.Repositories;
using Models.Entities;

public interface ITemplateVariableRepository : IRepositoryBase<Guid, TemplateVariableEntity>;
