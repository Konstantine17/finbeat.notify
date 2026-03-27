namespace FinBeat.Notify.Domain.Models.Dto.Templates.Sms;

/// <summary>
/// Creating an sms template message.
/// </summary>
/// <param name="TemplateId" example="otp">Unique identifier of the sms template.</param>
/// <param name="From" example="FinBeat">Sender's identifier or number.</param>
/// <param name="Text" example="Wellcome, {{UserName}}">Body of the sms message.</param>
public sealed record TemplateSmsCreateDto(
    string TemplateId,
    string From,
    string Text
);
