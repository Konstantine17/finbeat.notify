using System.Linq.Expressions;
using Utilities.Db.Abstractions.Models;
using Utilities.Db.Common.Models;

namespace FinBeat.Notify.Domain.Models.Intermediate.Requests;

using Dto.History;
using Entities.Email;
using Entities.Push;
using Entities.Sms;

public sealed record HistoryEmailRequest(Expression<Func<EmailMessageEntity, bool>> queryExpr, Pagination pagination)
    : IRequest<EntityBatch<EmailHistoryResponse>>;

public sealed record HistorySmsRequest(Expression<Func<SmsMessageEntity, bool>> queryExpr, Pagination pagination)
    : IRequest<EntityBatch<SmsHistoryResponse>>;

public sealed record HistoryPushRequest(Expression<Func<PushMessageEntity, bool>> queryExpr, Pagination pagination)
    : IRequest<EntityBatch<PushHistoryResponse>>;
