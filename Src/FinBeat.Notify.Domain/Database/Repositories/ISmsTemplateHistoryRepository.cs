using Utilities.Db.Abstractions.Repositories;

namespace FinBeat.Notify.Domain.Database.Repositories;

using Models.Entities.Sms;

public interface ISmsTemplateHistoryRepository : IRepositoryBase<long, SmsTemplateHistoryEntity>
{
    ValueTask<SmsTemplateHistoryEntity?> FindValueByTemplateIdAsync(string templateId,
        CancellationToken cancellationToken = default);
    
    ValueTask<IReadOnlyList<SmsTemplateHistoryEntity>> FindValueBySmsTemplateIdAsync(Guid smsTemplateId,
        CancellationToken cancellationToken = default);
    
    ValueTask<bool> RollbackAsync(long historyId, CancellationToken cancellationToken = default);
}
