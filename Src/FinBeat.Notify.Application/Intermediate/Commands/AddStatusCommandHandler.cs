namespace FinBeat.Notify.Application.Intermediate.Commands;

using Domain.Database.Repositories;
using Domain.Models.Entities;
using Domain.Models.Intermediate.Commands;

public sealed class AddStatusCommandHandler(
    IMessageStatusRepository statusRepository,
    TimeProvider timeProvider
) : ICommandHandler<AddStatusCommand>
{
    public async ValueTask<Unit> Handle(AddStatusCommand request, CancellationToken cancellationToken)
    {
        await statusRepository.InsertValueAsync(new MessageStatusEntity
            {
                MessageId = request.MessageId,
                ClientId = request.ClientId,
                Reference = request.Reference,
                ExternalClientId = request.ExternalClientId,
                MessageType = Enum.GetName(request.MessageType)!,
                Status = request.Status,
                ErrorMessage = request.Description,
                CreatedAt = timeProvider.GetUtcNow()
            },
            cancellationToken
        );
        return Unit.Value;
    }
}
