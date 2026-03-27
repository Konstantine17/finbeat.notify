namespace Utilities.Db.Abstractions.Repositories;

using Common;

public interface IKeyValueRepository<in TKey, TEntity>
	where TEntity : class, IEntity<TKey> 
	where TKey : struct
{
	ValueTask<TEntity> GetValueAsync(TKey id, CancellationToken cancellationToken = default);
	ValueTask<TEntity?> FindValueAsync(TKey id, CancellationToken cancellationToken = default);
	ValueTask<bool> ExistsValueAsync(TKey key, CancellationToken cancellationToken = default);
	ValueTask<bool> DeleteValueAsync(TKey id, CancellationToken cancellationToken = default);
}
