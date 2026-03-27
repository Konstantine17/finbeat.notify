namespace FinBeat.Notify.Domain.Models.Dto.Templates.Email;

/// <summary>
/// Creating an email template message.
/// </summary>
/// <param name="TemplateId" example="otp">Unique identifier of the email template.</param>
/// <param name="From" example="noreply@finbeat.tech">Sender's email address.</param>
/// <param name="Subject" example="Welcome">Subject of the email.</param>
/// <param name="Body" example="Wellcome, {{UserName}}">Body of the email message, which can contain HTML or plain text.</param>
/// <param name="IsHtml" example="false">Indicates whether the body of the email is in HTML format.</param>
public record TemplateEmailCreateDto(
    string TemplateId,
    string From,
    string Subject,
    string Body,
    bool IsHtml
    //ICollection<EmailTemplateVariableEntity> Variables
);
