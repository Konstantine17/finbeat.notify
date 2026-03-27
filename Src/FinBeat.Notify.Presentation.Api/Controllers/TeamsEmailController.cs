using FinBeat.Notify.Events;
using Microsoft.AspNetCore.Mvc;

namespace FinBeat.Notify.Presentation.Api.Controllers;

[ApiController]
[Route("api/teams-email")]
public sealed class TeamsEmailController : ControllerBase
{
    private readonly ITeamsEmailEventPublisher _publisher;
    private readonly ILogger<TeamsEmailController> _logger;

    public TeamsEmailController(ITeamsEmailEventPublisher publisher, ILogger<TeamsEmailController> logger)
    {
        _publisher = publisher;
        _logger = logger;
    }

    [HttpPost]
    [HttpPost]
    public async Task<IActionResult> Send([FromBody] TeamsEmailRequest request, CancellationToken ct)
    {
        if (!ModelState.IsValid)
            return ValidationProblem(ModelState);

        Dictionary<string, string>? attachments = null;
        if (request.Attachments is { Count: > 0 })
        {
            attachments = new Dictionary<string, string>(request.Attachments.Count);

            foreach (var (fileName, base64) in request.Attachments)
            {
                attachments[fileName] = base64;
            }
        }

        var evt = new EmailMessageEvent
        {
            Id = Guid.NewGuid(),
            Reference = request.Reference,
            ClientId = request.ClientId,

            IsTemplate = request.IsTemplate,
            ContentType = request.ContentType,

            Message = request.Message,
            Variables = request.Variables ?? new Dictionary<string, string>(),

            To = request.To,
            From = request.From,
            Subject = request.Subject,
            Attachments = attachments,
            Activity = Activity.Current?.Context
        };

        _logger.LogInformation("Publishing TEAMS email event {Id} to {To} subject={Subject}",
            evt.Id, evt.To, evt.Subject);

        await _publisher.PublishAsync(evt, ct);

        return Accepted(new { evt.Id });
    }

}
