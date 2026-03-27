namespace Utilities.Db.Abstractions.Repositories;

using Common;

public interface IRepositoryBase<in TKey, TEntity> :
	IKeyRepository<TKey, TEntity>
	where TEntity : class, IEntity<TKey>
	where TKey : struct
{
	public bool AutoCommitEnabled { get; set; }
	public DbContext Context { get; }
	ValueTask SaveChangesAsync(CancellationToken cancellationToken = default);
}

public interface IRepositoryBase<TEntity> :
	IQueryRepository<TEntity>, 
	IValueBaseRepository<TEntity>
	where TEntity : class, IEntity
{
	Task<TEntity> UpdateAsync(TEntity entity, CancellationToken cancellationToken = default) => UpdateValueAsync(entity, cancellationToken).AsTask();
	Task<TEntity> UpsertAsync(TEntity entity, CancellationToken cancellationToken = default) => UpsertValueAsync(entity, cancellationToken).AsTask();
	Task<TEntity> InsertAsync(TEntity entity, CancellationToken cancellationToken = default) => InsertValueAsync(entity, cancellationToken).AsTask();
	Task<List<TEntity>> InsertAsync(IEnumerable<TEntity> entities, CancellationToken cancellationToken = default) => InsertValueAsync(entities, cancellationToken).AsTask();
	Task<IEnumerable<TEntity>> UpdateAsync(IEnumerable<TEntity> entities, CancellationToken cancellationToken = default) => UpdateValueAsync(entities, cancellationToken).AsTask();
	Task DeleteAsync(TEntity model, CancellationToken cancellationToken = default) => DeleteValueAsync(model, cancellationToken).AsTask();
}
