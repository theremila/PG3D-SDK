namespace BestHTTP;

public sealed class OnBeforeRedirectionDelegate : MulticastDelegate
{

	public OnBeforeRedirectionDelegate(object object, IntPtr method) { }

	public override IAsyncResult BeginInvoke(HTTPRequest originalRequest, HTTPResponse response, Uri redirectUri, AsyncCallback callback, object object) { }

	public override bool EndInvoke(IAsyncResult result) { }

	public override bool Invoke(HTTPRequest originalRequest, HTTPResponse response, Uri redirectUri) { }

}
