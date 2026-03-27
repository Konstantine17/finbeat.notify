namespace FinBeat.Notify.Domain.Models.Entities.Email;

using Base;

/// <summary>
/// Represents an email template entity.
/// </summary>
public class EmailTemplateEntity : TemplateEntityBase
{
    /// <summary>
    /// Gets or sets the sender's email address.
    /// </summary>
    public string From { get; set; } = null!;

    /// <summary>
    /// Gets or sets the subject of the email template.
    /// </summary>
    public string Subject { get; set; } = null!;

    /// <summary>
    /// Gets or sets a value indicating whether the email body is in HTML format.
    /// </summary>
    public bool IsHtml { get; set; }
}

/// <summary>
/// Represents the history of changes made to an email template.
/// </summary>
public class EmailTemplateHistoryEntity : TemplateHistoryEntityBase
{
    /// <summary>
    /// Gets or sets the sender's email address at the time of the change.
    /// </summary>
    public string From { get; set; } = null!;

    /// <summary>
    /// Gets or sets the subject of the email template at the time of the change.
    /// </summary>
    public string Subject { get; set; } = null!;

    /// <summary>
    /// Gets or sets a value indicating whether the email body was in HTML format at the time of the change.
    /// </summary>
    public bool IsHtml { get; set; }
}
