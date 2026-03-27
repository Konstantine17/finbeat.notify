namespace FinBeat.Notify.Domain.Models.Dto.Templates.Push;

/// <summary>
/// Creating a push template notification.
/// </summary>
/// <param name="TemplateId" example="otp">Unique identifier of the push template.</param>
/// <param name="From" example=""></param>
/// <param name="Title" example="Welcome">Title of the push notification.</param>
/// <param name="Body" example="Wellcome, {{UserName}}">Body of the push notification.</param>
public sealed record TemplatePushCreateDto(
    string TemplateId,
    string? From,
    string Title,
    string Body
);
