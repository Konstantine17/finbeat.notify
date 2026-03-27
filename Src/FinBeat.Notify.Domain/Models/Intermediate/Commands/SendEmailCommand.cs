namespace FinBeat.Notify.Domain.Models.Intermediate.Commands;

/// <summary>
/// Represents a command to send an email.
/// </summary>
/// <param name="From">The sender's email address.</param>
/// <param name="To">The recipient's email address.</param>
/// <param name="Subject">The subject of the email.</param>
/// <param name="Body">The body content of the email.</param>
/// <param name="IsBodyHtml">Indicates whether the email body is in HTML format.</param>
/// <param name="Bcc">Optional list of email addresses to send a blind carbon copy (BCC).</param>
/// <param name="Attachments">Optional dictionary of attachments, where the key is the file name and the value is the file content as a byte array.</param>
/// <returns>A unique identifier for the email sending operation.</returns>
public sealed record SendEmailCommand(
    string From,
    string To,
    string Subject,
    string Body,
    bool IsBodyHtml,
    List<string>? Bcc = null,
    Dictionary<string, byte[]>? Attachments = null
) : ICommand<Guid>;
