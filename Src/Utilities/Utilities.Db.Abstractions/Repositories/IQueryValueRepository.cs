using System.Linq.Expressions;

namespace Utilities.Db.Abstractions.Repositories;

using Common;
using Common.Models;
using Models;

public interface IQueryValueRepository<TEntity> where TEntity : IEntity
{
	ValueTask<TEntity> GetValueAsync(Expression<Func<TEntity, bool>> query, CancellationToken cancellationToken = default);
	ValueTask<TEntity?> FindValueAsync(Expression<Func<TEntity, bool>> query, CancellationToken cancellationToken = default);
	ValueTask<bool> ExistsValueAsync(Expression<Func<TEntity, bool>> query, CancellationToken cancellationToken = default);
	ValueTask<int> CountValueAsync(Expression<Func<TEntity, bool>> query, CancellationToken cancellationToken = default);
	ValueTask<int> CountDistinctValueAsync<TKey>(Expression<Func<TEntity, bool>> query, Expression<Func<TEntity, TKey>> distinct, CancellationToken cancellationToken = default);
	ValueTask<EntityBatch<TEntity>> ListAllValueAsync(Expression<Func<TEntity, bool>> query, CancellationToken cancellationToken = default);
	ValueTask<EntityBatch<TEntity>> ListValueAsync(Expression<Func<TEntity, bool>> query, Pagination pagination, CancellationToken cancellationToken = default);
}
