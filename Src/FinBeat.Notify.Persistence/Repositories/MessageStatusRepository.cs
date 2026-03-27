using Utilities.Db.EntityFrameworkCore.NpgSql.Repositories;
using ZiggyCreatures.Caching.Fusion;

namespace FinBeat.Notify.Persistence.Repositories;

using Contexts;
using Domain.Database;
using Domain.Database.Repositories;
using Domain.Models.Entities;

public class MessageStatusRepository(NotifyContext ctx, IFusionCache cache)
    : RepositoryBase<Guid, MessageStatusEntity>(ctx), IMessageStatusRepository
{
    public ValueTask<MessageStatusEntity?> FindByMessageIdAsync(Guid id, CancellationToken cancellationToken = default)
        => cache.GetOrSetAsync<MessageStatusEntity?>(
            $"{CacheTags.MessageStatusKey}:{id}",
            async (token) =>
            {
                var ctx = (NotifyContext)Context;
                return await ctx.Set<MessageStatusEntity>()
                    .AsNoTracking()
                    .Where(x => x.MessageId == id)
                    .OrderByDescending(x => x.CreatedAt)
                    .FirstOrDefaultAsync(token)
                    ;
            },
            TimeSpan.FromMinutes(5),
            cancellationToken
        );

    public override async ValueTask<MessageStatusEntity> InsertValueAsync(MessageStatusEntity model, CancellationToken cancellationToken = default)
    {
        await cache.SetAsync(
            $"{CacheTags.MessageStatusKey}:{model.MessageId}",
            model,
            TimeSpan.FromMinutes(5),
            cancellationToken
        );
        return await base.InsertValueAsync(model, cancellationToken);
    }
}
