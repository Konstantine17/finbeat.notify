using System.Runtime.CompilerServices;
using System.Runtime.Serialization;

namespace Utilities.Db.Abstractions.Exceptions;

[Serializable]
public sealed class RecordNotFoundException : Exception
{
	public RecordNotFoundException() { }

	public RecordNotFoundException(string message) : base(message) { }
	public RecordNotFoundException(string message, Exception inner) : base(message, inner) { }

	public RecordNotFoundException(ref DefaultInterpolatedStringHandler message) : base(message.ToStringAndClear()) { }
	public RecordNotFoundException(ref DefaultInterpolatedStringHandler message, Exception inner) : base(message.ToStringAndClear(), inner) { }

	[Obsolete("This API supports obsolete formatter-based serialization. It should not be called or extended by application code.")]
	public RecordNotFoundException(SerializationInfo info, StreamingContext context) : base(info, context) { }
}
