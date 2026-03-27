using FinBeat.Notify.Events;

namespace FinBeat.Notify.Domain.Models.Contracts;

/// <summary>
/// Contract for message history query filter parameters
/// </summary>
public interface IMessageHistoryFilter
{
    /// <summary>
    /// Filter by recipient
    /// </summary>
    string? To { get; }
    
    /// <summary>
    /// Filter by external client identifier
    /// </summary>
    string? ClientId { get; }
    NotifyStatus? StatusId { get; }
}

/// <summary>
/// Extended contract for message history query filter parameters with sender filtering
/// </summary>
public interface IMessageHistoryFilterWithFrom : IMessageHistoryFilter
{
    /// <summary>
    /// Filter by sender
    /// </summary>
    string? From { get; }
}

