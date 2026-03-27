using FinBeat.Notify.Events;
using Microsoft.AspNetCore.Mvc;

namespace FinBeat.Notify.Presentation.Api.Endpoints.Messaging.Status;

public class PaginationQuery : PaginationQueryBase
{
    /// <summary>
    /// Represents the status of the notification to filter by.
    /// </summary>
    /// <example>2</example>
    [FromQuery] public NotifyStatus? Status { get; set; }

    /// <summary>
    /// Specifies the type of message to filter by (sms, email, push).
    /// </summary>
    /// <example>sms</example>
    [FromQuery] public string? MessageType { get; set; }

    /// <summary>
    /// Identifies the client to filter notifications for.
    /// </summary>
    /// <example>123</example>
    [FromQuery] public string? ClientId { get; set; }
    
    /// <summary>
    /// Indicates whether to include detailed message information in the response.
    /// </summary>
    [FromQuery] public bool? IncludeMessageInfo { get; set; }
}
