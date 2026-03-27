namespace FinBeat.Notify.Infrastructure.Messaging.ETL.Domain.Database;

using Models.Entities.Email;

public interface IEmailRepository : IMessageRepositoryBase<EmailEntity>
{
    Task<Dictionary<string, string>> GetAttachmentsAsync(long messageId,
        CancellationToken cancellationToken = default);
}
