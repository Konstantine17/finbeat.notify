namespace Utilities.Db.Common.Models;

public sealed record EntityBatch<T> : ModelList<T>
{
	public int PageSize { get; set; }
	public int CurrentPageNumber { get; set; }

	public int? AllPageCount { get; set; }
	public int? AllRecordsCount { get; set; }

	public EntityBatch() { }

	public EntityBatch(List<T> records, int? count = null)
	{
		Records = records;
		PageSize = records.Count;
		AllPageCount = count is > 0
			? (count + (records.Count - 1)) / records.Count
			: null;
		AllRecordsCount = count;
		CurrentPageNumber = count is > 0 ? (int) (count / records.Count) : -1;
	}
}
