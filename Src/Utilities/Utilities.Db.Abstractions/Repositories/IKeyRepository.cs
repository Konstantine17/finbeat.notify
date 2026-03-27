namespace Utilities.Db.Abstractions.Repositories;

using Common;

public interface IKeyRepository<in TKey, TEntity> : 
	IRepositoryBase<TEntity>,
	IKeyValueRepository<TKey, TEntity>
	where TEntity : class, IEntity<TKey> 
	where TKey : struct
{
	Task<TEntity> GetAsync(TKey id, CancellationToken cancellationToken = default) => GetValueAsync(id, cancellationToken).AsTask();
	Task<TEntity?> FindAsync(TKey id, CancellationToken cancellationToken = default) => FindValueAsync(id, cancellationToken).AsTask();
	Task<bool> ExistsAsync(TKey key, CancellationToken cancellationToken = default) => ExistsValueAsync(key, cancellationToken).AsTask();
	public Task<bool> DeleteAsync(TKey id, CancellationToken cancellationToken = default) => DeleteValueAsync(id, cancellationToken).AsTask();
}
