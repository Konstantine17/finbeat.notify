using System.Linq.Expressions;

namespace Utilities.Db.Abstractions.Repositories;

using Common;
using Common.Models;
using Models;

public interface IQueryRepository<TEntity> :
	IQueryValueRepository<TEntity>
	where TEntity : class, IEntity 
{
	Task<TEntity> GetAsync(Expression<Func<TEntity, bool>> query, CancellationToken cancellationToken = default) => GetValueAsync(query, cancellationToken).AsTask();
	Task<TEntity?> FindAsync(Expression<Func<TEntity, bool>> query, CancellationToken cancellationToken = default) => FindValueAsync(query, cancellationToken).AsTask();
	Task<bool> ExistsAsync(Expression<Func<TEntity, bool>> query, CancellationToken cancellationToken = default) => ExistsValueAsync(query, cancellationToken).AsTask();
	Task<int> CountAsync(Expression<Func<TEntity, bool>> query, CancellationToken cancellationToken = default) => CountValueAsync(query, cancellationToken).AsTask();
	Task<int> CountDistinctAsync<TKey>(Expression<Func<TEntity, bool>> query, Expression<Func<TEntity, TKey>> distinct, CancellationToken cancellationToken = default) => CountDistinctValueAsync(query, distinct, cancellationToken).AsTask();
	
	Task<EntityBatch<TEntity>> ListAllAsync(Expression<Func<TEntity, bool>> query, CancellationToken cancellationToken = default) => ListAllValueAsync(query, cancellationToken).AsTask();
	Task<EntityBatch<TEntity>> ListAsync(Expression<Func<TEntity, bool>> query, Pagination pagination, CancellationToken cancellationToken = default) => ListValueAsync(query, pagination, cancellationToken).AsTask();
}
