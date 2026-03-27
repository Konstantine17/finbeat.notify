using FinBeat.Notify.Domain.Models.Contracts;
using FinBeat.Notify.Events;
using Microsoft.AspNetCore.Mvc;

namespace FinBeat.Notify.Presentation.Api.Endpoints.History;

public class PaginationHistoryQueryBase : PaginationQueryBase, IMessageHistoryFilter
{
    /// <summary>
    /// Represents the recipient of the notification to filter by.
    /// </summary>
    /// <example>email@example.com</example>
    [FromQuery] public string? To { get; set; }

    /// <summary>
    /// Specifies the type of message to filter by (sms, email, push).
    /// </summary>
    /// <example>sms</example>
    //[FromQuery] public string? MessageType { get; set; }

    /// <summary>
    /// Identifies the client to filter notifications for.
    /// </summary>
    /// <example>123</example>
    [FromQuery] public string? ClientId { get; set; }
    [FromQuery] public NotifyStatus? StatusId { get; }
}
