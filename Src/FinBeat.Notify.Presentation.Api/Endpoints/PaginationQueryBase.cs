using Microsoft.AspNetCore.Mvc;

namespace FinBeat.Notify.Presentation.Api.Endpoints;

public abstract class PaginationQueryBase
{
    /// <summary>
    /// The page number to retrieve. Default is 1.
    /// </summary>
    /// <example>1</example>
    [FromQuery]
    public int? Page { get; set; }

    /// <summary>
    /// The number of items per page. Default is 10.
    /// </summary>
    /// <example>10</example>
    [FromQuery]
    public int? PageSize { get; set; }

    /// <summary>
    /// Indicates whether to include the total count of items in the response. Default is false.
    /// </summary>
    /// <example>false</example>
    [FromQuery]
    public bool? IncludeCount { get; set; }
}
