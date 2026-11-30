namespace WebSocketSharp;

internal class HttpResponse : HttpBase
{
	private string _code; //Field offset: 0x28
	private string _reason; //Field offset: 0x30

	public CookieCollection Cookies
	{
		 get { } //Length: 80
	}

	public bool HasConnectionClose
	{
		 get { } //Length: 116
	}

	public bool IsProxyAuthenticationRequired
	{
		 get { } //Length: 61
	}

	public bool IsRedirect
	{
		 get { } //Length: 105
	}

	public bool IsUnauthorized
	{
		 get { } //Length: 61
	}

	public bool IsWebSocketResponse
	{
		 get { } //Length: 327
	}

	public string StatusCode
	{
		 get { } //Length: 7
	}

	private HttpResponse(string code, string reason, Version version, NameValueCollection headers) { }

	public CookieCollection get_Cookies() { }

	public bool get_HasConnectionClose() { }

	public bool get_IsProxyAuthenticationRequired() { }

	public bool get_IsRedirect() { }

	public bool get_IsUnauthorized() { }

	public bool get_IsWebSocketResponse() { }

	public string get_StatusCode() { }

	internal static HttpResponse Parse(String[] headerParts) { }

	public virtual string ToString() { }

}
