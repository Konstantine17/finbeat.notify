namespace Utilities.Db.Common.Models;

public sealed record ModelAll<T> : ModelList<T>
{
	public static readonly ModelAll<T> Empty = new([]);

	public ModelAll(List<T> records) => Records = records;
}
