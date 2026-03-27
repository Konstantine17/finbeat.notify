using Utilities.Db.Abstractions.Repositories;

namespace FinBeat.Notify.Domain.Database.Repositories;

using Models.Entities.Email;
using Models.Entities.Push;
using Models.Entities.Sms;

public interface IEmailTemplateRepository : IRepositoryBase<Guid, EmailTemplateEntity>
{
    ValueTask<EmailTemplateEntity?> FindValueByTemplateIdAsync(string templateId,
        CancellationToken cancellationToken = default);
}

public interface ISmsTemplateRepository : IRepositoryBase<Guid, SmsTemplateEntity>
{
    ValueTask<SmsTemplateEntity?> FindValueByTemplateIdAsync(string templateId,
        CancellationToken cancellationToken = default);
}

public interface IPushTemplateRepository : IRepositoryBase<Guid, PushTemplateEntity>
{
    ValueTask<PushTemplateEntity?> FindValueByTemplateIdAsync(string templateId,
        CancellationToken cancellationToken = default);
}
