namespace FinBeat.Notify.Domain.Models.Dto.Messaging;

/// <summary>
/// Represents a template email message to be sent.
/// </summary>
public sealed class TemplateEmailMessageDto : IMessageBase
{
    /// <summary>
    /// Reference id, if applicable. This can be used to track the message in the sender's system.
    /// </summary>
    /// <example>123</example>
    public string? Reference { get; set; }

    /// <summary>
    /// Client identifier, if applicable.
    /// <example>456</example>
    /// </summary>
    public string? ClientId { get; set; }

    /// <summary>
    /// Unique identifier of the template.
    /// </summary>
    /// <example>welcome</example>
    public required string TemplateId { get; set; }

    /// <summary>
    /// Recipient email address.
    /// </summary>
    /// <example>mail@example.com</example>
    public required string To { get; set; }

    /// <summary>
    /// List of BCC (Blind Carbon Copy) email addresses.
    /// </summary>
    public List<string>? Bcc { get; set; }

    /// <summary>
    /// A dictionary of variables to be used in the email template.
    /// </summary>
    /// <example>{"username": "John Doe"}</example>
    public Dictionary<string, string> Variables { get; set; } = new();

    /// <summary>
    /// A dictionary of attachments where the key is the file name and the value is the file content as a byte array.
    /// </summary>
    /// <example>{"file.pdf": "aHR0cHM6Ly96c3ZAa29uY29yZC5kZXYgLSB0aGUgYmVzdCBjIyBkZXZlbG9wZXI="}</example>
    public Dictionary<string, string>? Attachments { get; set; }
}
