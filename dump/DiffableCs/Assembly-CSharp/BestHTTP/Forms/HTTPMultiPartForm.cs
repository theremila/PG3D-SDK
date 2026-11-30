namespace BestHTTP.Forms;

public sealed class HTTPMultiPartForm : HTTPFormBase
{
	private string Boundary; //Field offset: 0x20
	private Byte[] CachedData; //Field offset: 0x28

	public HTTPMultiPartForm() { }

	public virtual Byte[] GetData() { }

	public virtual void PrepareRequest(HTTPRequest request) { }

}
