namespace FinBeat.Notify.Domain.Models.Dto.Templates.Sms.History;

/// <summary>
/// Represents the result of a template sms history query.
/// </summary>
/// <param name="Id" example="5">Identifier of the sms history record.</param>
/// <param name="TemplateId" example="otp">Unique identifier of the sms template.</param>
/// <param name="EntityId" example="1D500467-CAA1-43B7-8F00-138BFD52074B">Unique identifier of the entity associated with the sms.</param>
/// <param name="From" example="FinBeat">Sender's sms identifier or name.</param>
/// <param name="Text" example="Wellcome, {{UserName}}">Body of the sms.</param>
/// <param name="CreatedAt" example="2025-07-08T12:11:08.417Z">Creation timestamp of the template record.</param>
/// <param name="UpdatedAt">Creation timestamp of the template record.</param>
/// <param name="DeletedAt">Deletion timestamp of the template record, if applicable.</param>
/// <param name="HistoryCreatedAt" example="2025-07-08T12:11:08.417Z">Creation timestamp of the sms history record.</param>
/// <param name="Operation" example="CREATE">Operation performed on the sms history record (e.g., "CREATE", "UPDATE", "DELETE").</param>
public sealed record TemplateSmsHistoryResultDto(
    long Id,
    string TemplateId,
    Guid EntityId,
    string From,
    string Text,
    DateTimeOffset CreatedAt,
    DateTimeOffset? UpdatedAt,
    DateTimeOffset? DeletedAt,
    DateTimeOffset HistoryCreatedAt,
    string Operation
);
