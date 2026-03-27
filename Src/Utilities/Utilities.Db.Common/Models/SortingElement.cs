using System.Linq.Expressions;
using System.Reflection;

namespace Utilities.Db.Common.Models;

public record SortingElement<T>
{
	public Expression<Func<T, object>> Expression { get; init; } = null!;

	public SortingType Type { get; init; }

	public PropertyInfo GetExpressionProperty()
	{
		if (Expression.Body is UnaryExpression { Operand: MemberExpression member })
		{
			return (PropertyInfo)member.Member;
		}

		throw new ArgumentException("Unable to map expression property");
	}
}
