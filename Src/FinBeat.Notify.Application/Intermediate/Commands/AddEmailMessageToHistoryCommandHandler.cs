namespace FinBeat.Notify.Application.Intermediate.Commands;

using Domain.Database.Repositories;
using Domain.Models.Entities;
using Domain.Models.Entities.Email;
using Domain.Models.Intermediate.Commands;
using Events;

public sealed partial class AddEmailMessageToHistoryCommandHandler(
    IEmailMessageRepository messageRepository,
    ITemplateVariableRepository templateVariableRepository
) : ICommandHandler<AddEmailMessageToHistoryCommand>
{
    public async ValueTask<Unit> Handle(AddEmailMessageToHistoryCommand request, CancellationToken cancellationToken)
    {
        messageRepository.AutoCommitEnabled = false;
        templateVariableRepository.AutoCommitEnabled = false;

        var entity = Mapper.MapToEntity(request.Event);
        entity.ExternalClientId = request.ExternalClientId;

        await messageRepository.InsertValueAsync(entity, cancellationToken);

        var variablesEntities = Mapper.MapToVariablesEntity(request.Event);
        if (variablesEntities.Count > 0)
            await templateVariableRepository.InsertValueAsync(variablesEntities, cancellationToken);

        await messageRepository.Context.SaveChangesAsync(cancellationToken);
        await templateVariableRepository.Context.SaveChangesAsync(cancellationToken);
        return Unit.Value;
    }

    [Mapper(RequiredMappingStrategy = RequiredMappingStrategy.Target), ExcludeFromCodeCoverage]
    private static partial class Mapper
    {
        [MapValue(nameof(EmailMessageEntity.CreatedAt), Use = nameof(CreatedAt))]
        [MapProperty(nameof(EmailMessageEvent.Bcc), nameof(EmailMessageEntity.Bcc), Use = nameof(ConcatBcc))]
        [MapProperty(nameof(EmailMessageEvent.ContentType), nameof(EmailMessageEntity.IsBodyHtml), Use = nameof(IsBodyHtml))]
        public static partial EmailMessageEntity MapToEntity(EmailMessageEvent messageEvent);

        public static List<TemplateVariableEntity> MapToVariablesEntity(EmailMessageEvent messageEvent
        ) => messageEvent.Variables
            .Select(messageEventVariable => new TemplateVariableEntity
            {
                MessageId = messageEvent.Id,
                Key = messageEventVariable.Key,
                Value = messageEventVariable.Value
            })
            .ToList();

        private static bool IsBodyHtml(ContentType contentType) => contentType == ContentType.Html;

        private static DateTimeOffset CreatedAt() => DateTimeOffset.UtcNow;
        private static string? ConcatBcc(List<string>? bcc) => bcc is null ? null : string.Join(";", bcc);
    }
}