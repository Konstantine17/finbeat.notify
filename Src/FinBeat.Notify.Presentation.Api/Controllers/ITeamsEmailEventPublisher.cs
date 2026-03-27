using FinBeat.Notify.Events;

namespace FinBeat.Notify.Presentation.Api.Controllers
{
    public interface ITeamsEmailEventPublisher
    {
        Task PublishAsync(EmailMessageEvent evt, CancellationToken ct);
    }
}
