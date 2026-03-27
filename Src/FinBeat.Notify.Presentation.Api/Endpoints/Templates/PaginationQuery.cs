using Microsoft.AspNetCore.Mvc;

namespace FinBeat.Notify.Presentation.Api.Endpoints.Templates;

/// <summary>
/// Represents a query for pagination parameters.
/// </summary>
public class PaginationQuery : PaginationQueryBase
{
    /// <summary>
    /// A filter to apply to the "from" field in the query. This is used to filter results based on a specific condition.
    /// </summary>
    /// <example>noreply@finbeat.tech</example>
    [FromQuery]
    public string? FromFilter { get; set; }
    
    /// <summary>
    /// An optional template identifier to filter the results. This can be partial or full match.
    /// </summary>
    /// <example>template-id</example>
    [FromQuery]
    public string? TemplateId { get; set; }
}
