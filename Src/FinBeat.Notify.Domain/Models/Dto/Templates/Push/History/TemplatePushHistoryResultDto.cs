namespace FinBeat.Notify.Domain.Models.Dto.Templates.Push.History;

/// <summary>
/// Represents the result of a template push history query.
/// </summary>
/// <param name="Id" example="5">Identifier of the push history record.</param>
/// <param name="TemplateId" example="otp">Unique identifier of the push template.</param>
/// <param name="EntityId" example="1D500467-CAA1-43B7-8F00-138BFD52074B">Unique identifier of the entity associated with the push.</param>
/// <param name="From" example=""></param>
/// <param name="Title" example="Welcome">Title of the push notification.</param>
/// <param name="Body" example="Wellcome, {{UserName}}">Body of the push notification.</param>
/// <param name="CreatedAt" example="2025-07-08T12:11:08.417Z">Creation timestamp of the template record.</param>
/// <param name="UpdatedAt">Creation timestamp of the template record.</param>
/// <param name="DeletedAt">Deletion timestamp of the template record, if applicable.</param>
/// <param name="HistoryCreatedAt" example="2025-07-08T12:11:08.417Z">Creation timestamp of the push history record.</param>
/// <param name="Operation" example="CREATE">Operation performed on the push history record (e.g., "CREATE", "UPDATE", "DELETE").</param>
public record TemplatePushHistoryResultDto(
    long Id,
    string TemplateId,
    Guid EntityId,
    string? From,
    string Title,
    string Body,
    DateTimeOffset CreatedAt,
    DateTimeOffset? UpdatedAt,
    DateTimeOffset? DeletedAt,
    DateTimeOffset HistoryCreatedAt,
    string Operation
);
