namespace FinBeat.Notify.Application.Intermediate.Commands;

using Domain.Database.Repositories;
using Domain.Models.Entities;
using Domain.Models.Entities.Push;
using Domain.Models.Intermediate.Commands;
using Events;

public sealed partial class AddPushMessageToHistoryCommandHandler(
    IPushMessageRepository messageRepository,
    ITemplateVariableRepository templateVariableRepository
) : ICommandHandler<AddPushMessageToHistoryCommand>
{
    public async ValueTask<Unit> Handle(AddPushMessageToHistoryCommand request, CancellationToken cancellationToken)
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
        [MapValue(nameof(PushMessageEntity.CreatedAt), Use = nameof(CreatedAt))]
        public static partial PushMessageEntity MapToEntity(PushMessageEvent messageEvent);

        public static List<TemplateVariableEntity> MapToVariablesEntity(PushMessageEvent messageEvent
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