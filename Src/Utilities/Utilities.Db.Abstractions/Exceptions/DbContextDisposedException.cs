using System.Runtime.Serialization;

namespace Utilities.Db.Abstractions.Exceptions;

[Serializable]
public sealed class DbContextDisposedException<T> : ObjectDisposedException
{
	public DbContextDisposedException() : this($"The DbContext \"{typeof(T).Name}\" has been disposed") { }
	
	[Obsolete("This API supports obsolete formatter-based serialization. It should not be called or extended by application code.")]
	public DbContextDisposedException(SerializationInfo info, StreamingContext context) : base(info, context) { }
    
	public DbContextDisposedException(string? message) : base(message) { }
	public DbContextDisposedException(string? message, Exception innerException) : base(message, innerException) { }

#if NET6_0_OR_GREATER
	public DbContextDisposedException(ref System.Runtime.CompilerServices.DefaultInterpolatedStringHandler message) : base(message.ToStringAndClear()) { }
	public DbContextDisposedException(ref System.Runtime.CompilerServices.DefaultInterpolatedStringHandler message, Exception innerException) : base(message.ToStringAndClear(), innerException) { }
#endif
}
