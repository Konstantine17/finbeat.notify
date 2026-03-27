namespace FinBeat.Notify.Domain.Models.Dto.Messaging;

/// <summary>
/// Represents a request to send an SMS message.
/// </summary>
public class SmsRequestDto : IMessageBase
{
    /// <summary>
    /// Reference id, if applicable. This can be used to track the message in the sender's system.
    /// </summary>
    /// <example>122</example>
    public string? Reference { get; set; }

    /// <summary>
    /// Client identifier, if applicable.
    /// <example>456</example>
    /// </summary>
    public string? ClientId { get; set; }

    /// <summary>
    /// Unique identifier of the template.
    /// </summary>
    /// <example>otp</example>
    public required string TemplateId { get; set; }
    
    /// <summary>
    /// Recipient phone number.
    /// </summary>
    /// <example>+3812345678</example>
    public required string To { get; set; }
    
    /// <summary>
    /// A dictionary of variables to be used in the email template.
    /// </summary>
    /// <example>{"code": "12345"}</example>
    public Dictionary<string, string> Variables { get; set; } = new();
}
