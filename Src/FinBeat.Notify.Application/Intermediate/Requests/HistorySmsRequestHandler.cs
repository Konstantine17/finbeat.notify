using FinBeat.Notify.Events;
using Utilities.Db.Common.Models;

namespace FinBeat.Notify.Application.Intermediate.Requests;

using FinBeat.Notify.Domain.Models.Intermediate.Requests;
using Domain.Database.Repositories;
using Domain.Models.Dto.History;
using Domain.Models.Entities.Sms;

public partial class HistorySmsRequestHandler(
    ISmsMessageRepository repository,
    IMessageStatusRepository statusRepository
    )
    : IRequestHandler<HistorySmsRequest, EntityBatch<SmsHistoryResponse>>
{
    public async ValueTask<EntityBatch<SmsHistoryResponse>> Handle(
        HistorySmsRequest request,
        CancellationToken cancellationToken
    )
    {
        var messages = await repository.ListValueAsync(
            request.queryExpr,
            request.pagination,
            cancellationToken
        );

        if (messages.Records.Count <= 0)
            return new EntityBatch<SmsHistoryResponse>([], 0);

        var result = new EntityBatch<SmsHistoryResponse>()
        {
            AllPageCount = messages.AllPageCount,
            AllRecordsCount = messages.AllRecordsCount,
            CurrentPageNumber = messages.CurrentPageNumber,
            PageSize = messages.PageSize,
            Records = new List<SmsHistoryResponse>()
        };

        foreach (var message in messages.Records)
        {
            var statuses = await statusRepository
                .ListAllValueAsync(x => x.MessageId == message.Id, cancellationToken);
            var matchingStatus = statuses.Records
                .OrderByDescending(x => x.CreatedAt)
                .First();
            result.Records.Add(Mapper.ToDto(message, matchingStatus.Status, matchingStatus.ErrorMessage));
        }

        return result;
    }

    [Mapper, ExcludeFromCodeCoverage]
    internal static partial class Mapper
    {

        [MapProperty(nameof(SmsMessageEntity.CreatedAt), nameof(SmsHistoryResponse.SendDate))]
        public static partial SmsHistoryResponse ToDto(SmsMessageEntity entity, NotifyStatus status, string? errorMessage = null);
    }
}
