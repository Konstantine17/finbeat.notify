namespace FinBeat.Notify.Domain.Models.Dto.Templates.Sms;

/// <summary>
/// Represents a data transfer object for updating an sms template.
/// </summary>
/// <param name="Id" example="3372BB82-7F0A-4DA8-B0C6-9AA05763C91A">Unique key of the sms template in database.</param>
/// <param name="TemplateId" example="otp">Unique identifier of the sms template.</param>
/// <param name="From" example="FinBeat">Sender's sms identifier or number.</param>
/// <param name="Text" example="Wellcome, {{UserName}}">Body of the sms message, which can contain HTML or plain text.</param>
public record UpdateTemplateSmsDto(
    Guid Id,
    string? TemplateId,
    string? From,
    string? Text
);
