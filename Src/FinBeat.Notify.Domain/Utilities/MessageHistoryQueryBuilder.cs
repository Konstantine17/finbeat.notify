using System.Linq.Expressions;
using FinBeat.Notify.Domain.Models.Contracts;
using FinBeat.Notify.Domain.Models.Entities.Email;
using FinBeat.Notify.Domain.Models.Entities.Push;
using FinBeat.Notify.Domain.Models.Entities.Sms;

namespace FinBeat.Notify.Domain.Utilities;

/// <summary>
/// Builder for constructing query expressions for message history filtering
/// </summary>
public static class MessageHistoryQueryBuilder
{
    /// <summary>
    /// Builds a query expression for Email message entities based on filter parameters
    /// </summary>
    /// <param name="filter">Filter parameters</param>
    /// <returns>Expression predicate for filtering email messages</returns>
    public static Expression<Func<EmailMessageEntity, bool>> BuildEmailQuery(IMessageHistoryFilterWithFrom filter)
    {
        return entity =>
            (string.IsNullOrWhiteSpace(filter.From) || entity.From == filter.From) &&
            (string.IsNullOrWhiteSpace(filter.To) || entity.To == filter.To) &&
            (string.IsNullOrWhiteSpace(filter.ClientId) || entity.ExternalClientId == filter.ClientId);
    }

    /// <summary>
    /// Builds a query expression for SMS message entities based on filter parameters
    /// </summary>
    /// <param name="filter">Filter parameters</param>
    /// <returns>Expression predicate for filtering SMS messages</returns>
    public static Expression<Func<SmsMessageEntity, bool>> BuildSmsQuery(IMessageHistoryFilter filter)
    {
        return entity =>
            (string.IsNullOrWhiteSpace(filter.To) || entity.To == filter.To) &&
            (string.IsNullOrWhiteSpace(filter.ClientId) || entity.ExternalClientId == filter.ClientId);
    }

    /// <summary>
    /// Builds a query expression for Push message entities based on filter parameters
    /// </summary>
    /// <param name="filter">Filter parameters</param>
    /// <returns>Expression predicate for filtering push messages</returns>
    public static Expression<Func<PushMessageEntity, bool>> BuildPushQuery(IMessageHistoryFilter filter)
    {
        return entity =>
            (string.IsNullOrWhiteSpace(filter.To) || entity.To == filter.To) &&
            (string.IsNullOrWhiteSpace(filter.ClientId) || entity.ExternalClientId == filter.ClientId);
    }
}
