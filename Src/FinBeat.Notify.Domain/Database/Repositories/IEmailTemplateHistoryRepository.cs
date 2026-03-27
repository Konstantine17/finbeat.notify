using Utilities.Db.Abstractions.Repositories;

namespace FinBeat.Notify.Domain.Database.Repositories;

using Models.Entities.Email;

public interface IEmailTemplateHistoryRepository : IRepositoryBase<long, EmailTemplateHistoryEntity>
{
    ValueTask<EmailTemplateHistoryEntity?> FindValueByTemplateIdAsync(string templateId,
        CancellationToken cancellationToken = default);
    
    ValueTask<IReadOnlyList<EmailTemplateHistoryEntity>> FindValueByEmailTemplateIdAsync(Guid emailTemplateId,
        CancellationToken cancellationToken = default);
    
    ValueTask<bool> RollbackAsync(long historyId, CancellationToken cancellationToken = default);
}
