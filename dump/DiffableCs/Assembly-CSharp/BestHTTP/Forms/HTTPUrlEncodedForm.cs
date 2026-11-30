namespace BestHTTP.Forms;

public sealed class HTTPUrlEncodedForm : HTTPFormBase
{
	private const int EscapeTreshold; //Field offset: 0x0
	private Byte[] CachedData; //Field offset: 0x20

	public HTTPUrlEncodedForm() { }

	public static string EscapeString(string originalString) { }

	public virtual Byte[] GetData() { }

	public virtual void PrepareRequest(HTTPRequest request) { }

}
