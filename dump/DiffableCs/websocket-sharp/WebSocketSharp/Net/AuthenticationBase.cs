namespace WebSocketSharp.Net;

internal abstract class AuthenticationBase
{
	private AuthenticationSchemes _scheme; //Field offset: 0x10
	internal NameValueCollection Parameters; //Field offset: 0x18

	public AuthenticationSchemes Scheme
	{
		 get { } //Length: 6
	}

	protected AuthenticationBase(AuthenticationSchemes scheme, NameValueCollection parameters) { }

	internal static string CreateNonceValue() { }

	public AuthenticationSchemes get_Scheme() { }

	internal static NameValueCollection ParseParameters(string value) { }

	internal abstract string ToBasicString() { }

	internal abstract string ToDigestString() { }

	public virtual string ToString() { }

}
