namespace Utilities.Db.EntityFrameworkCore.NpgSql.Repositories;

using Abstractions.Exceptions;
using Abstractions.Models;
using Abstractions.Repositories;
using Common;
using Common.Models;
using Extensions;

public abstract class RepositoryBase<TEntity>(DbContext context) : IRepositoryBase<TEntity>
    where TEntity : class, IEntity
{
    public bool AutoCommitEnabled { get; set; } = true;

    public virtual async ValueTask<TEntity> GetValueAsync(Expression<Func<TEntity, bool>> query,
        CancellationToken cancellationToken)
    {
        Context.ThrowIfContextDisposed();
        return await Context.Set<TEntity>()
                   .Where(query)
                   .AsNoTracking()
                   .FirstOrDefaultAsync(cancellationToken: cancellationToken)
               ?? throw new InvalidOperationException("Entity not found");
    }

    public virtual async ValueTask<TEntity?> FindValueAsync(Expression<Func<TEntity, bool>> query,
        CancellationToken cancellationToken = default)
    {
        Context.ThrowIfContextDisposed();
        return await Context.Set<TEntity>().FirstOrDefaultAsync(query, cancellationToken: cancellationToken);
    }

    public virtual async ValueTask<bool> ExistsValueAsync(Expression<Func<TEntity, bool>> query, CancellationToken cancellationToken = default)
    {
        Context.ThrowIfContextDisposed();
        return await Context
            .Set<TEntity>()
            .Where(query)
            .AnyAsync(cancellationToken);
    }

    public virtual async ValueTask<int> CountValueAsync(Expression<Func<TEntity, bool>> query, CancellationToken cancellationToken = default)
    {
        Context.ThrowIfContextDisposed();
        return await Context
            .Set<TEntity>()
            .Where(query)
            .CountAsync(cancellationToken);
    }

    public virtual async ValueTask<int> CountDistinctValueAsync<TKey>(Expression<Func<TEntity, bool>> query, Expression<Func<TEntity, TKey>> distinct,
        CancellationToken cancellationToken = default)
    {
        Context.ThrowIfContextDisposed();

        return await Context
            .Set<TEntity>()
            .Where(query)
            .OrderBy(distinct)
            .Distinct()
            .CountAsync(cancellationToken);
    }

    public virtual async ValueTask<EntityBatch<TEntity>> ListAllValueAsync(Expression<Func<TEntity, bool>> query, CancellationToken cancellationToken = default)
    {
        Context.ThrowIfContextDisposed();
		
        var records = await Context
            .Set<TEntity>()
            .Where(query)
            .AsNoTracking()
            .ToListAsync(cancellationToken);
		
        return new EntityBatch<TEntity>(records, records.Count);
    }

    public virtual async ValueTask<EntityBatch<TEntity>> ListValueAsync(Expression<Func<TEntity, bool>> query, Pagination pagination, CancellationToken cancellationToken = default)
    {
        Context.ThrowIfContextDisposed();
        var records = await Context
            .Set<TEntity>()
            .Where(query)
            .Skip((pagination.PageNumber - 1) * pagination.PageSize)
            .Take(pagination.PageSize)
            .AsNoTracking()
            .ToListAsync(cancellationToken: cancellationToken);

        int? count = null;
        if (pagination.IncludeCount)
            count = await Context.Set<TEntity>().CountAsync(query, cancellationToken: cancellationToken).ConfigureAwait(false);

        return new EntityBatch<TEntity>
        {
            AllPageCount = count > 0 ? (count + (pagination.PageSize - 1)) / pagination.PageSize : null,
            Records = records,
            CurrentPageNumber = pagination.PageNumber,
            PageSize = pagination.PageSize,
            AllRecordsCount = count
        };
    }

    public DbContext Context { get; } = context;

    public virtual async ValueTask SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        Context.ThrowIfContextDisposed();
        if (AutoCommitEnabled)
            await Context.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
    }

    public virtual async ValueTask<TEntity> UpdateValueAsync(TEntity entity, CancellationToken cancellationToken = default)
    {
        Context.ThrowIfContextDisposed();
		
        Context.Set<TEntity>().Update(entity);
        await SaveChangesAsync(cancellationToken);
		
        return entity;
    }

    public virtual ValueTask<TEntity> UpsertValueAsync(TEntity entity, CancellationToken cancellationToken = default)
        => throw new NotImplementedException();

    public virtual async ValueTask<TEntity> InsertValueAsync(TEntity entity, CancellationToken cancellationToken = default)
    {
        Context.ThrowIfContextDisposed();
        await Context.Set<TEntity>().AddAsync(entity, cancellationToken);
        await SaveChangesAsync(cancellationToken);
        return entity;
    }

    public virtual async ValueTask<List<TEntity>> InsertValueAsync(IEnumerable<TEntity> entities, CancellationToken cancellationToken = default)
    {
        var modelsList = entities.ToList();

        Context.ThrowIfContextDisposed();
		
        foreach (var model in modelsList) Context.Entry(model).State = EntityState.Added;

        await SaveChangesAsync(cancellationToken);

        return modelsList;
    }

    public virtual async ValueTask<IEnumerable<TEntity>> UpdateValueAsync(IEnumerable<TEntity> entities, CancellationToken cancellationToken = default)
    {
        var modelList = entities.ToList();
        Context.ThrowIfContextDisposed();

        foreach (var model in modelList) Context.Entry(model).State = EntityState.Modified;

        await Context.SaveChangesAsync(cancellationToken);

        return modelList;
    }

    public virtual async ValueTask<EntityBatch<TEntity>> ListAllValueAsync(CancellationToken cancellationToken = default)
    {
        Context.ThrowIfContextDisposed();
        var records = await Context
            .Set<TEntity>()
            .AsNoTracking()
            .ToListAsync(cancellationToken);
		
        return new EntityBatch<TEntity>(records, records.Count);
    }

    public virtual async ValueTask DeleteValueAsync(TEntity entity, CancellationToken cancellationToken = default)
    {
        Context.ThrowIfContextDisposed();
        Context.Set<TEntity>().Remove(entity);
        await SaveChangesAsync(cancellationToken);
    }
}

public abstract class RepositoryBase<TKey, TEntity>(DbContext context)
    : RepositoryBase<TEntity>(context), IRepositoryBase<TKey, TEntity>
    where TEntity : class, IEntity<TKey>
    where TKey : struct
{
    private readonly DbContext _context = context;

    public virtual async ValueTask<TEntity> GetValueAsync(TKey id, CancellationToken cancellationToken = default)
    {
        return await _context
                   .ThrowIfContextDisposed()
                   .Set<TEntity>()
                   .AsNoTracking()
                   .FirstOrDefaultAsync(x => Equals(x.Id, id), cancellationToken) 
               ?? throw new RecordNotFoundException($"Record with id={id} was not found");
    }

    public virtual async ValueTask<TEntity?> FindValueAsync(TKey id, CancellationToken cancellationToken = default)
        => await _context
            .ThrowIfContextDisposed()
            .Set<TEntity>()
            .AsNoTracking()
            .FirstOrDefaultAsync(x => Equals(x.Id, id), cancellationToken: cancellationToken);

    public virtual async ValueTask<bool> ExistsValueAsync(TKey id, CancellationToken cancellationToken = default)
        => await _context
            .ThrowIfContextDisposed()
            .Set<TEntity>()
            .AsNoTracking()
            .AnyAsync(x => Equals(x.Id, id), cancellationToken: cancellationToken);

    public virtual async ValueTask<bool> DeleteValueAsync(TKey id, CancellationToken cancellationToken = default)
    {
        var entity = await _context
            .Set<TEntity>()
            .FirstOrDefaultAsync(x => Equals(x.Id, id), cancellationToken: cancellationToken);
        if (entity is null) return false;
        _context.Set<TEntity>().Remove(entity);
        await SaveChangesAsync(cancellationToken);
        return true;
    }
}
