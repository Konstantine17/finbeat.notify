using FinBeat.Notify.Events;
using System.ComponentModel.DataAnnotations;

namespace FinBeat.Notify.Presentation.Api.Controllers
{
    public class TeamsEmailRequest
    {
        [Required] public string To { get; set; } = default!;
        [Required] public string From { get; set; } = default!;
        [Required] public string Subject { get; set; } = default!;
        [Required] public string Message { get; set; } = default!;

        public bool IsTemplate { get; set; }

        public Dictionary<string, string> Variables { get; set; } = new();

        public Dictionary<string, string>? Attachments { get; set; }

        public string? Reference { get; set; }
        public Guid? ClientId { get; set; }

        public ContentType ContentType { get; set; } = ContentType.PlainText;
    }
}
