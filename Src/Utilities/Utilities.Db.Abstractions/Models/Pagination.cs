namespace Utilities.Db.Abstractions.Models;

public sealed record Pagination
{
    public int PageSize { get; init; }
    public int PageNumber { get; init; }
    public bool IncludeCount { get; init; }

    public Pagination(int PageSize, int PageNumber = 1, bool IncludeCount = false)
    {
        if (PageSize <= 0)
            throw new ArgumentOutOfRangeException(nameof(PageSize), PageSize, "PageSize must be greater than 0.");
        
        if (PageNumber < 1)
            throw new ArgumentOutOfRangeException(nameof(PageNumber), PageNumber, "PageNumber must be at least 1.");

        this.PageSize = PageSize;
        this.PageNumber = PageNumber;
        this.IncludeCount = IncludeCount;
    }
}
