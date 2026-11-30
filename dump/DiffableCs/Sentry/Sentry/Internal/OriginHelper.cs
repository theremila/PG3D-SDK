namespace Sentry.Internal;

[Extension]
[Nullable(0)]
[NullableContext(1)]
internal static class OriginHelper
{
	private static readonly Regex ValidOrigin; //Field offset: 0x0

	private static OriginHelper() { }

	[NullableContext(2)]
	public static bool IsValidOrigin(string value) { }

	[Extension]
	public static void SetOrigin(ISpan span, string origin) { }

	internal static string TryParse(string origin) { }

}
