namespace Utilities.Db.Common.Models;

public abstract record ModelList<T>
{
	public List<T> Records { get; set; } = [];
}
