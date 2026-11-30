namespace BestHTTP;

internal static class HTTPProtocolFactory
{

	public static HTTPResponse Get(SupportedProtocols protocol, HTTPRequest request, Stream stream, bool isStreamed, bool isFromCache) { }

	public static SupportedProtocols GetProtocolFromUri(Uri uri) { }

	public static bool IsSecureProtocol(Uri uri) { }

}
