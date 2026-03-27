namespace FinBeat.Notify.Domain.Models.Dto.Templates.Email.History;

/// <summary>
/// Represents the result of a template email history query.
/// </summary>
/// <param name="Id" example="5">Identifier of the email history record.</param>
/// <param name="TemplateId" example="otp">Unique identifier of the email template.</param>
/// <param name="EntityId" example="1D500467-CAA1-43B7-8F00-138BFD52074B">Unique identifier of the entity associated with the email.</param>
/// <param name="From" example="noreply@finbeat.tech">Sender's email address.</param>
/// <param name="Subject" example="Welcome">Subject of the email.</param>
/// <param name="Body" example="Wellcome, {{UserName}}">Body of the email.</param>
/// <param name="IsHtml" example="false">Indicates whether the email body is in HTML format.</param>
/// <param name="CreatedAt" example="2025-07-08T12:11:08.417Z">Creation timestamp of the template record.</param>
/// <param name="UpdatedAt">Creation timestamp of the template record.</param>
/// <param name="DeletedAt">Deletion timestamp of the template record, if applicable.</param>
/// <param name="HistoryCreatedAt" example="2025-07-08T12:11:08.417Z">Creation timestamp of the email history record.</param>
/// <param name="Operation" example="CREATE">Operation performed on the email history record (e.g., "CREATE", "UPDATE", "DELETE").</param>
public record TemplateEmailHistoryResultDto(
    long Id,
    string TemplateId,
    Guid EntityId,
    string From,
    string Subject,
    string Body,
    bool IsHtml,
    DateTimeOffset CreatedAt,
    DateTimeOffset? UpdatedAt,
    DateTimeOffset? DeletedAt,
    DateTimeOffset HistoryCreatedAt,
    string Operation
);
