using FinBeat.Notify.Events;
using Utilities.Db.Common.Models;

namespace FinBeat.Notify.Application.Intermediate.Requests;

using Domain.Database.Repositories;
using Domain.Models.Dto.History;
using Domain.Models.Entities.Email;
using Domain.Models.Intermediate.Requests;

public partial class HistoryEmailRequestHandler(
    IEmailMessageRepository repository,
    IMessageStatusRepository statusRepository
    )
    : IRequestHandler<HistoryEmailRequest, EntityBatch<EmailHistoryResponse>>
{
    public async ValueTask<EntityBatch<EmailHistoryResponse>> Handle(
        HistoryEmailRequest request,
        CancellationToken cancellationToken
    )
    {
        var messages = await repository.ListValueAsync(
            request.queryExpr,
            request.pagination,
            cancellationToken
        );

        if (messages.Records.Count <= 0)
            return new EntityBatch<EmailHistoryResponse>([], 0);

        var result = new EntityBatch<EmailHistoryResponse>()
        {
            AllPageCount = messages.AllPageCount,
            AllRecordsCount = messages.AllRecordsCount,
            CurrentPageNumber = messages.CurrentPageNumber,
            PageSize = messages.PageSize,
            Records = new List<EmailHistoryResponse>()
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
        [MapProperty(nameof(EmailMessageEntity.CreatedAt), nameof(EmailHistoryResponse.SendDate))]
        [MapProperty(nameof(EmailMessageEntity.Bcc), nameof(EmailHistoryResponse.Bcc), Use = nameof(MapBcc))]
        public static partial EmailHistoryResponse ToDto(EmailMessageEntity entity, NotifyStatus status, string? errorMessage = null);

        public static List<string>? MapBcc(string? bcc) =>
            string.IsNullOrWhiteSpace(bcc)
                ? null
                : bcc.Split([',', ';'], StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries)
                    .ToList();
    }
}
