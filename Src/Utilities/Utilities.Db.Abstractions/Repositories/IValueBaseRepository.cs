namespace Utilities.Db.Abstractions.Repositories;

using Common;
using Common.Models;

public interface IValueBaseRepository<TEntity>
	where TEntity : class, IEntity
{
	ValueTask<TEntity> UpdateValueAsync(TEntity model, CancellationToken cancellationToken = default);
	ValueTask<TEntity> UpsertValueAsync(TEntity model, CancellationToken cancellationToken = default); 
	ValueTask<TEntity> InsertValueAsync(TEntity model, CancellationToken cancellationToken = default);
	ValueTask<List<TEntity>> InsertValueAsync(IEnumerable<TEntity> models, CancellationToken cancellationToken = default);
	ValueTask<IEnumerable<TEntity>> UpdateValueAsync(IEnumerable<TEntity> models, CancellationToken cancellationToken = default); 
	ValueTask<EntityBatch<TEntity>> ListAllValueAsync(CancellationToken cancellationToken = default);
	ValueTask DeleteValueAsync(TEntity model, CancellationToken cancellationToken = default);
}
