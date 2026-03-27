namespace FinBeat.Notify.Domain.Models.Dto.Templates.Push;

/// <summary>
/// Represents the result of a push template operation.
/// </summary>
/// <param name="Id" example="1D500467-CAA1-43B7-8F00-138BFD52074B">Unique key of the push template in database.</param>
/// <param name="TemplateId" example="otp">Unique identifier of the push template.</param>
/// <param name="From" example=""></param>
/// <param name="Title" example="Welcome">Title of the push.</param>
/// <param name="Body" example="Wellcome, {{UserName}}">Body of the push notification.</param>
/// <param name="CreatedAt" example="2025-07-08T12:11:08.417Z">Creation date and time of the push template.</param>
/// <param name="UpdatedAt">Last update date and time of the push template.</param>
public sealed record TemplatePushResultDto(
    Guid Id,
    string TemplateId,
    string? From,
    string Title,
    string Body,
    DateTimeOffset CreatedAt,
    DateTimeOffset? UpdatedAt
);
