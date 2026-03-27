using Microsoft.AspNetCore.Mvc;

namespace FinBeat.Notify.Presentation.Api.Endpoints.Templates;

/// <summary>
/// Represents a query for pagination parameters.
/// </summary>
public class PaginationHistoryQuery : PaginationQueryBase
{
    /// <summary>
    /// A filter to apply to the "from" field in the query. This is used to filter results based on a specific condition.
    /// </summary>
    /// <example>noreply@finbeat.tech</example>
    [FromQuery]
    public string? FromFilter { get; set; }

    /// <summary>
    /// A filter to apply to the "operation" field in the query. This is used to filter results based on a specific operation.
    /// </summary>
    /// <example>UPDATE</example>
    [FromQuery]
    public string? OperationFilter { get; set; }

    /// <summary>
    /// A filter to apply to the "templateId" field in the query. This is used to filter results based on a specific template ID.
    /// </summary>
    /// <example>welcome_message</example>
    [FromQuery]
    public string? TemplateIdFilter { get; set; }
}
