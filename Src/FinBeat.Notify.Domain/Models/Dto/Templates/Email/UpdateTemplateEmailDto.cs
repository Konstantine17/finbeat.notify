namespace FinBeat.Notify.Domain.Models.Dto.Templates.Email;

/// <summary>
/// Represents a data transfer object for updating an email template.
/// </summary>
/// <param name="Id" example="3372BB82-7F0A-4DA8-B0C6-9AA05763C91A">Unique key of the email template in database.</param>
/// <param name="TemplateId" example="otp">Unique identifier of the email template.</param>
/// <param name="From" example="noreply@finbeat.tech">Sender's email address.</param>
/// <param name="Subject" example="Welcome">Subject of the email.</param>
/// <param name="Body" example="Wellcome, {{UserName}}">Body of the email message, which can contain HTML or plain text.</param>
/// <param name="IsHtml" example="false">Indicates whether the body of the email is in HTML format.</param>
public record UpdateTemplateEmailDto(
    Guid Id,
    string? TemplateId,
    string? From,
    string? Subject,
    string? Body,
    bool? IsHtml
    //ICollection<EmailTemplateVariableEntity> Variables
);
