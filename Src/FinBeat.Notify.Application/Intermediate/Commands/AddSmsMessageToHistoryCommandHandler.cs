namespace FinBeat.Notify.Application.Intermediate.Commands;

using Domain.Database.Repositories;
using Domain.Models.Entities;
using Domain.Models.Entities.Sms;
using Domain.Models.Intermediate.Commands;
using Events;

public sealed partial class AddSmsMessageToHistoryCommandHandler(
    ISmsMessageRepository messageRepository,
    ITemplateVariableRepository templateVariableRepository
) : ICommandHandler<AddSmsMessageToHistoryCommand>
{
    public async ValueTask<Unit> Handle(AddSmsMessageToHistoryCommand request, CancellationToken cancellationToken)
    {
        messageRepository.AutoCommitEnabled = false;
        templateVariableRepository.AutoCommitEnabled = false;

        var entity = Mapper.MapToEntity(request.Event);
        entity.ExternalClientId = request.ExternalClientId;
        if (string.IsNullOrWhiteSpace(entity.From))
        {
            entity.From = string.Empty;
        }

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
        [MapValue(nameof(SmsMessageEntity.CreatedAt), Use = nameof(CreatedAt))]
        public static partial SmsMessageEntity MapToEntity(SmsMessageEvent messageEvent);

        public static List<TemplateVariableEntity> MapToVariablesEntity(SmsMessageEvent messageEvent
        ) => messageEvent.Variables
            .Select(messageEventVariable => new TemplateVariableEntity
            {
                MessageId = messageEvent.Id,
                Key = messageEventVariable.Key,
                Value = messageEventVariable.Value
            })
            .ToList();

        private static DateTimeOffset CreatedAt() => DateTimeOffset.UtcNow;
    }
}