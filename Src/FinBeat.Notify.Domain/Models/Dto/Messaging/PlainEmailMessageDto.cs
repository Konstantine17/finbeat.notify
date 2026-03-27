namespace FinBeat.Notify.Domain.Models.Dto.Messaging;

/// <summary>
/// Represents a plain email message to be sent.
/// </summary>
public class PlainEmailMessageDto : IMessageBase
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
    /// Subject of the email.
    /// </summary>
    /// <example>Welcome</example>
    public required string Subject { get; set; } = string.Empty;

    /// <summary>
    /// Sender's email address.
    /// </summary>
    /// <example>example@finbeat.tech</example>
    public required string From { get; set; } = string.Empty;
    
    /// <summary>
    /// Recipient email address.
    /// </summary>
    /// <example>mail@example.com</example>
    public required string To { get; set; } = string.Empty;
    
    /// <summary>
    /// List of BCC (Blind Carbon Copy) email addresses.
    /// </summary>
    /// <example>["mail1@example.com", "mail2@example.com"]</example>
    public List<string>? Bcc { get; set; }
    
    /// <summary>
    /// Indicates whether the body of the email is in HTML format.
    /// </summary>
    public bool? IsBodyHtml { get; set; }
    
    /// <summary>
    /// Body of the email message. This can be plain text or HTML depending on the IsBodyHtml property.
    /// </summary>
    /// <example>Hello, welcome to our service!</example>
    public required string Body { get; set; }
    
    /// <summary>
    /// A dictionary of attachments where the key is the file name and the value is the file content as a byte array.
    /// </summary>
    /// <example>{"file.pdf": "aHR0cHM6Ly96c3ZAa29uY29yZC5kZXYgLSB0aGUgYmVzdCBjIyBkZXZlbG9wZXI="}</example>
    public Dictionary<string, string>? Attachments { get; set; }
}
