namespace WebSocketSharp;

internal class HttpRequest : HttpBase
{
	private string _method; //Field offset: 0x28
	private string _uri; //Field offset: 0x30

	private HttpRequest(string method, string uri, Version version, NameValueCollection headers) { }

	internal HttpRequest(string method, string uri) { }

	internal static HttpRequest CreateConnectRequest(Uri uri) { }

	internal static HttpRequest CreateWebSocketRequest(Uri uri) { }

	internal HttpResponse GetResponse(Stream stream, int millisecondsTimeout) { }

	public void SetCookies(CookieCollection cookies) { }

	public virtual string ToString() { }

}
