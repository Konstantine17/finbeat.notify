namespace FinBeat.Notify.Domain.Models.Entities.Push;

using Base;

public class PushTemplateEntity : TemplateEntityBase
{
    /// <summary>
    /// Gets or sets the unique identifier of the client associated with the push template.
    /// </summary>
    public string Title { get; set; } = string.Empty;
    public string? From { get; set; }
}

public class PushTemplateHistoryEntity : TemplateHistoryEntityBase
{
    /// <summary>
    /// Gets or sets the title of the Push template.
    /// </summary>
    public string Title { get; set; } = string.Empty;
    public string? From { get; set; }
}
