using Microsoft.EntityFrameworkCore;

namespace FinBeat.Notify.Infrastructure.Messaging.ETL.Persistence.Repositories;

using Contexts;
using Domain.Database;
using Domain.Models.Entities;
using Events;
using Notify.Domain.Utilities;

internal sealed class EventRepository(EtlContext ctx) : IEventRepository
{
    public async Task AddEventIdAsync(long messageId, Guid eventId, MessageType type,
        CancellationToken cancellationToken = default)
    {
        await ctx.Set<ExternalIdEntity>().AddAsync(new ExternalIdEntity
        {
            InternalId = messageId,
            ExternalId = eventId.ToString(),
            Type = type.GetMessageTypeString()
        }, cancellationToken);
        await ctx.SaveChangesAsync(cancellationToken);
    }

    public async Task<long?> FindMessageIdAsync(Guid eventId, MessageType type,
        CancellationToken cancellationToken = default)
    {
        return (await ctx.Set<ExternalIdEntity>()
                .AsNoTracking()
                .FirstOrDefaultAsync(
                    x => x.ExternalId == eventId.ToString() &&
                         x.Type == type.GetMessageTypeString(),
                    cancellationToken)
            )?.InternalId;
    }
}
