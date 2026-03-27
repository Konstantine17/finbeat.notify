using System.Runtime.CompilerServices;
using System.Runtime.Serialization;

namespace Utilities.Db.Abstractions.Exceptions;

[Serializable]
public sealed class RecordAlreadyExistsException : Exception
{
	public RecordAlreadyExistsException() { }

	public RecordAlreadyExistsException(string message) : base(message) { }
	public RecordAlreadyExistsException(string message, Exception inner) : base(message, inner) { }

	public RecordAlreadyExistsException(ref DefaultInterpolatedStringHandler message) : base(message.ToStringAndClear()) { }
	public RecordAlreadyExistsException(ref DefaultInterpolatedStringHandler message, Exception inner) : base(message.ToStringAndClear(), inner) { }

	[Obsolete("This API supports obsolete formatter-based serialization. It should not be called or extended by application code.")]
	public RecordAlreadyExistsException(SerializationInfo info, StreamingContext context) : base(info, context) { }
}
