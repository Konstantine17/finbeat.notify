namespace FinBeat.Notify.Domain.Models.Dto.Messaging;

/// <summary>
/// Represents the result of a message publish operation.
/// </summary>
/// <param name="MessageId">The unique identifier of message.</param>
public record PublishResult(Guid MessageId);
