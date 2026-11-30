namespace System.Text.Json;

[Extension]
internal static class JsonReaderHelper
{
	public static readonly UTF8Encoding s_utf8Encoding; //Field offset: 0x0

	private static JsonReaderHelper() { }

	[Extension]
	public static bool ContainsSpecialCharacters(ReadOnlySpan<Char> text) { }

	public static ValueTuple<Int32, Int32> CountNewLines(ReadOnlySpan<Byte> data) { }

	internal static string GetTextFromUtf8(ReadOnlySpan<Byte> utf8Text) { }

	public static string GetUnescapedString(ReadOnlySpan<Byte> utf8Source) { }

	internal static int GetUtf8ByteCount(ReadOnlySpan<Char> text) { }

	internal static int GetUtf8FromText(ReadOnlySpan<Char> text, Span<Byte> dest) { }

	[Extension]
	public static int IndexOfQuoteOrAnyControlOrBackSlash(ReadOnlySpan<Byte> span) { }

	public static bool IsHexDigit(byte nextByte) { }

	public static bool IsTokenTypePrimitive(JsonTokenType tokenType) { }

	private static int LocateFirstFoundByte(ulong match) { }

	private static int LocateFirstFoundByte(Vector<Byte> match) { }

	[Extension]
	internal static JsonValueKind ToValueKind(JsonTokenType tokenType) { }

	public static string TranscodeHelper(ReadOnlySpan<Byte> utf8Unescaped) { }

	private static bool TryEncodeToUtf8Bytes(uint scalar, Span<Byte> utf8Destination, out int bytesWritten) { }

	public static bool TryGetEscapedDateTimeOffset(ReadOnlySpan<Byte> source, out DateTimeOffset value) { }

	private static bool TryUnescape(ReadOnlySpan<Byte> source, Span<Byte> destination, int idx, out int written) { }

	internal static void Unescape(ReadOnlySpan<Byte> source, Span<Byte> destination, out int written) { }

	internal static void Unescape(ReadOnlySpan<Byte> source, Span<Byte> destination, int idx, out int written) { }

}
