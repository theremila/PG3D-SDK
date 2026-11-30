namespace WebSocketSharp.Net;

internal sealed class HttpUtility
{
	private static Char[] _hexChars; //Field offset: 0x0
	private static object _sync; //Field offset: 0x8

	private static HttpUtility() { }

	private static int getChar(string s, int offset, int length) { }

	internal static Encoding GetEncoding(string contentType) { }

	private static int getInt(byte b) { }

	public static string UrlDecode(string s) { }

	public static string UrlDecode(string s, Encoding encoding) { }

	private static void writeCharBytes(char c, IList buffer, Encoding encoding) { }

}
