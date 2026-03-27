namespace FinBeat.Notify.Domain.Models.Dto.Templates.Email;

/// <summary>
/// Represents the result of an email template operation.
/// </summary>
/// <param name="Id" example="1D500467-CAA1-43B7-8F00-138BFD52074B">Unique key of the email template in database.</param>
/// <param name="TemplateId" example="otp">Unique identifier of the email template.</param>
/// <param name="From" example="noreply@finbeat.tech">Sender's email address.</param>
/// <param name="Subject" example="Welcome">Subject of the email.</param>
/// <param name="Body" example="Wellcome, {{UserName}}">Body of the email message, which can contain HTML or plain text.</param>
/// <param name="IsHtml" example="false">Indicates whether the body of the email is in HTML format.</param>
/// <param name="CreatedAt" example="2025-07-08T12:11:08.417Z">Creation date and time of the email template.</param>
/// <param name="UpdatedAt">Last update date and time of the email template.</param>
public record TemplateEmailResultDto(
    Guid Id,
    string TemplateId,
    string From,
    string Subject,
    string Body,
    bool IsHtml,
    DateTimeOffset CreatedAt,
    DateTimeOffset? UpdatedAt
);
