namespace WebSocketSharp.Net;

internal class AuthenticationResponse : AuthenticationBase
{
	[CompilerGenerated]
	private static Func<String, Boolean> CS$<>9__CachedAnonymousMethodDelegate1; //Field offset: 0x0
	private uint _nonceCount; //Field offset: 0x20

	internal uint NonceCount
	{
		internal get { } //Length: 13
	}

	internal AuthenticationResponse(NetworkCredential credentials) { }

	internal AuthenticationResponse(AuthenticationChallenge challenge, NetworkCredential credentials, uint nonceCount) { }

	internal AuthenticationResponse(AuthenticationSchemes scheme, NameValueCollection parameters, NetworkCredential credentials, uint nonceCount) { }

	[CompilerGenerated]
	private static bool <initAsDigest>b__0(string qop) { }

	private static string createA1(string username, string password, string realm) { }

	private static string createA1(string username, string password, string realm, string nonce, string cnonce) { }

	private static string createA2(string method, string uri) { }

	private static string createA2(string method, string uri, string entity) { }

	internal static string CreateRequestDigest(NameValueCollection parameters) { }

	internal uint get_NonceCount() { }

	private static string hash(string value) { }

	private void initAsDigest() { }

	internal virtual string ToBasicString() { }

	internal virtual string ToDigestString() { }

}
