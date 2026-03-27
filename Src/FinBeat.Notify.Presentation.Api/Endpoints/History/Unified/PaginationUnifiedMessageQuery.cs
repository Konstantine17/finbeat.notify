using FinBeat.Notify.Domain.Models.Contracts;
using FinBeat.Notify.Events;
using FluentValidation;
using Microsoft.AspNetCore.Mvc;

namespace FinBeat.Notify.Presentation.Api.Endpoints.History.Unified;

/// <summary>
/// Represents a query for unified message history with MessageType filter
/// </summary>
public class PaginationUnifiedMessageQuery : PaginationHistoryQueryBase, IMessageHistoryFilterWithFrom
{
    /// <summary>
    /// Filter by message type (Email, Sms, Push). If not specified, returns all message types.
    /// </summary>
    /// <example>Email</example>
    [FromQuery]
    public string? MessageType { get; set; }
    
    /// <summary>
    /// A filter to apply to the "from" field in the query. This is used to filter results based on a specific condition.
    /// </summary>
    /// <example>noreply@finbeat.tech</example>
    [FromQuery]
    public string? From { get; set; }
    [FromQuery]
    public NotifyStatus? StatusId { get; set; }
}

[UsedImplicitly]
public class PaginationUnifiedMessageQueryValidator : AbstractValidator<PaginationUnifiedMessageQuery>
{
    public PaginationUnifiedMessageQueryValidator()
    {
        RuleFor(x => x.Page).GreaterThanOrEqualTo(1);
        RuleFor(x => x.PageSize).InclusiveBetween(1, 100);
        RuleFor(x => x.MessageType)
            .Must(BeAValidMessageType)
            .When(x => !string.IsNullOrWhiteSpace(x.MessageType))
            .WithMessage("MessageType must be one of: Email, Sms, Push");
    }

    private bool BeAValidMessageType(string? messageType)
    {
        if (string.IsNullOrWhiteSpace(messageType))
            return true;

        return messageType.Equals("Email", StringComparison.OrdinalIgnoreCase) ||
               messageType.Equals("Sms", StringComparison.OrdinalIgnoreCase) ||
               messageType.Equals("Push", StringComparison.OrdinalIgnoreCase);
    }
}

