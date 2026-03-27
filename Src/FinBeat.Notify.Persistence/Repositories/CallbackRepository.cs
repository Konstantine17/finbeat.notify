using Utilities.Db.EntityFrameworkCore.NpgSql.Repositories;
using ZiggyCreatures.Caching.Fusion;

namespace FinBeat.Notify.Persistence.Repositories;

using Contexts;
using Domain.Database;
using Domain.Database.Repositories;
using Domain.Models.Entities;

internal sealed class CallbackRepository(NotifyContext ctx, IFusionCache cache)
    : RepositoryBase<Guid, CallbackEntity>(ctx), ICallbackRepository
{
    public async ValueTask<CallbackEntity?> FindByClientIdAsync(Guid clientId,
        CancellationToken cancellationToken = default)
        => await cache.GetOrSetAsync(
            $"{CacheTags.CallbackKey}:{clientId}",
            async token => await ctx
                .Set<CallbackEntity>()
                .AsNoTracking()
                .FirstOrDefaultAsync(c => c.ClientId == clientId, token),
            TimeSpan.FromMinutes(10),
            cancellationToken
        );
}
