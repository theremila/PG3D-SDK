namespace Xsolla.Core;

public static class ParseUtils
{
	private static readonly JsonSerializerSettings serializerSettings; //Field offset: 0x0

	private static ParseUtils() { }

	public static TData FromJson(string json) { }

	private static Error ParseError(string json) { }

	public static string ToJson(TData data) { }

	public static bool TryGetValueFromUrl(string url, ParseParameter parameter, out string value) { }

	public static bool TryParseError(string json, out Error error) { }

}
