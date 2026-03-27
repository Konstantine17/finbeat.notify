namespace FinBeat.Notify.Domain.Models.Dto.Templates.Sms;

/// <summary>
/// Represents the result of an sms template operation.
/// </summary>
/// <param name="Id" example="1D500467-CAA1-43B7-8F00-138BFD52074B">Unique key of the sms template in database.</param>
/// <param name="TemplateId" example="otp">Unique identifier of the sms template.</param>
/// <param name="From" example="FinBeat">Sender's sms identifier or number.</param>
/// <param name="Text" example="Wellcome, {{UserName}}">Body of the sms message.</param>
/// <param name="CreatedAt" example="2025-07-08T12:11:08.417Z">Creation date and time of the sms template.</param>
/// <param name="UpdatedAt">Last update date and time of the sms template.</param>
public sealed record TemplateSmsResultDto(
    Guid Id,
    string TemplateId,
    string? From,
    string Text,
    DateTimeOffset CreatedAt,
    DateTimeOffset? UpdatedAt = null
);
