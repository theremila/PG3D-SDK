namespace BestHTTP;

public sealed class OnDownloadProgressDelegate : MulticastDelegate
{

	public OnDownloadProgressDelegate(object object, IntPtr method) { }

	public override IAsyncResult BeginInvoke(HTTPRequest originalRequest, long downloaded, long downloadLength, AsyncCallback callback, object object) { }

	public override void EndInvoke(IAsyncResult result) { }

	public override void Invoke(HTTPRequest originalRequest, long downloaded, long downloadLength) { }

}
