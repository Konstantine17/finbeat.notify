namespace FinBeat.Notify.Domain.Models.Dto.Templates.Push;

/// <summary>
/// Represents a data transfer object for updating a push template.
/// </summary>
/// <param name="Id" example="3372BB82-7F0A-4DA8-B0C6-9AA05763C91A">Unique key of the push template in database.</param>
/// <param name="TemplateId" example="otp">Unique identifier of the push template.</param>
/// <param name="From" example=""></param>
/// <param name="Title" example="Welcome">Title of the push.</param>
/// <param name="Body" example="Wellcome, {{UserName}}">Body of the push notification.</param>
public sealed record UpdateTemplatePushDto(
    Guid Id,
    string? TemplateId,
    string? From,
    string? Title,
    string? Body
);
