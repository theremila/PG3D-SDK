namespace WebSocketSharp.Net;

public enum AuthenticationSchemes : int
{
	None = 0,
	Digest = 1,
	Basic = 8,
	Anonymous = 32768,
}
