namespace BestHTTP;

public sealed class OnUploadProgressDelegate : MulticastDelegate
{

	public OnUploadProgressDelegate(object object, IntPtr method) { }

	public override IAsyncResult BeginInvoke(HTTPRequest originalRequest, long uploaded, long uploadLength, AsyncCallback callback, object object) { }

	public override void EndInvoke(IAsyncResult result) { }

	public override void Invoke(HTTPRequest originalRequest, long uploaded, long uploadLength) { }

}
