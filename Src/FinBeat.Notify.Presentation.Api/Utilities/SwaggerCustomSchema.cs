namespace FinBeat.Notify.Presentation.Api.Utilities;

using System.Runtime.InteropServices;
using System.Text;
using System.Text.RegularExpressions;

internal static partial class SwaggerCustomSchema
{
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	[GeneratedRegex(@"\`\d+")] private static partial Regex GenericTypeArguments();

	internal static string GetTypeNameWithoutSuffixes(Type x)
	{
		var typeNameBuilder = new StringBuilder();
		
		// Add namespace prefix to differentiate types with the same name from different namespaces
		// This handles cases like FinBeat.Notify.Events.MessageType vs FinBeat.Notify.Domain.Models.Dto.History.MessageType
		if (x.Namespace != null && x.Namespace.StartsWith("FinBeat.Notify", StringComparison.Ordinal))
		{
			// Extract a meaningful namespace qualifier
			var namespaceParts = x.Namespace.Split('.');
			if (namespaceParts.Length > 2)
			{
				// Use the third part of the namespace as a prefix (e.g., "Events", "Domain", etc.)
				var qualifier = namespaceParts[2];
				
				// For Domain types, add more specific qualifier if available
				if (qualifier == "Domain" && namespaceParts.Length > 4)
				{
					// For types like FinBeat.Notify.Domain.Models.Dto.History.MessageType
					// Use the last meaningful part before the type name
					qualifier = namespaceParts[namespaceParts.Length - 1];
				}
				
				typeNameBuilder.Append(qualifier);
			}
		}
		
		typeNameBuilder.Append(x.Name);

		if (TryAppendGenericArguments(x, ref typeNameBuilder))
			return StripGenericArgsAndDtoSuffix(typeNameBuilder);

		StripDtoSuffix(typeNameBuilder);
		return typeNameBuilder.ToString();
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	private static bool TryAppendGenericArguments(Type x, ref StringBuilder typeNameBuilder)
	{
		if (!x.IsGenericType)
			return false;

		Span<Type> genericArguments = x.GetGenericArguments();
		ref var genericArgumentsReference = ref MemoryMarshal.GetReference(genericArguments);

		AppendGenericTypeNames(ref typeNameBuilder, ref genericArgumentsReference, genericArguments.Length);

		return true;
	}

	private static void AppendGenericTypeNames(ref StringBuilder typeNameBuilder, ref Type genericArgumentsReference, int length)
	{
		for ( int i = 0; i < length; i++ )
		{
			if (i > 0)
				typeNameBuilder.Append("And");

			var argumentType = Unsafe.Add(ref genericArgumentsReference, i);

			if (TryAppendGenericArguments(argumentType, ref typeNameBuilder))
				typeNameBuilder.Append("With");

			typeNameBuilder.Append(argumentType.Name);
		}
	}
	
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	private static void StripDtoSuffix(StringBuilder typeNameBuilder)
	{
		typeNameBuilder.Replace("Dto", string.Empty);
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	private static string StripGenericArgsAndDtoSuffix(StringBuilder typeNameBuilder)
	{
		return GenericTypeArguments().Replace(typeNameBuilder.ToString(), string.Empty).Replace("Dto", string.Empty, StringComparison.Ordinal);
	}
}
