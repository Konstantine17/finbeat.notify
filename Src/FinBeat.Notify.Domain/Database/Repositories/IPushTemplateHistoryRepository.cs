using Utilities.Db.Abstractions.Repositories;

namespace FinBeat.Notify.Domain.Database.Repositories;

using Models.Entities.Push;

public interface IPushTemplateHistoryRepository : IRepositoryBase<long, PushTemplateHistoryEntity>
{
    ValueTask<PushTemplateHistoryEntity?> FindValueByTemplateIdAsync(string templateId,
        CancellationToken cancellationToken = default);
    
    ValueTask<IReadOnlyList<PushTemplateHistoryEntity>> FindValueByPushTemplateIdAsync(Guid pushTemplateId,
        CancellationToken cancellationToken = default);
    
    ValueTask<bool> RollbackAsync(long historyId, CancellationToken cancellationToken = default);
}
