namespace BestHTTP;

public sealed class OnRequestFinishedDelegate : MulticastDelegate
{

	public OnRequestFinishedDelegate(object object, IntPtr method) { }

	public override IAsyncResult BeginInvoke(HTTPRequest originalRequest, HTTPResponse response, AsyncCallback callback, object object) { }

	public override void EndInvoke(IAsyncResult result) { }

	public override void Invoke(HTTPRequest originalRequest, HTTPResponse response) { }

}
