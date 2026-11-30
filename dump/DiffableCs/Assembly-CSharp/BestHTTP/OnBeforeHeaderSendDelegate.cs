namespace BestHTTP;

public sealed class OnBeforeHeaderSendDelegate : MulticastDelegate
{

	public OnBeforeHeaderSendDelegate(object object, IntPtr method) { }

	public override IAsyncResult BeginInvoke(HTTPRequest req, AsyncCallback callback, object object) { }

	public override void EndInvoke(IAsyncResult result) { }

	public override void Invoke(HTTPRequest req) { }

}
