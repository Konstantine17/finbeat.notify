namespace Utilities.Db.EntityFrameworkCore.NpgSql.Extensions;

using Abstractions.Exceptions;

public static class PersistenceDisposedThrowExtensions
{
	public static TContext ThrowIfContextDisposed<TContext>(this TContext? context) where TContext : DbContext
	{
		return context ?? throw new DbContextDisposedException<TContext>();
	}
}
