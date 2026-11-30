//Type is in global namespace

[Extension]
[Nullable(0)]
[NullableContext(2)]
internal static class ArgumentNullExceptionExtensions
{

	[DoesNotReturn]
	private static void Throw(string paramName) { }

	public static void ThrowIfNull(object argument, string paramName = null) { }

}
