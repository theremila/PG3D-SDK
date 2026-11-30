namespace BestHTTP;

internal sealed class HTTPConnectionRecycledDelegate : MulticastDelegate
{

	public HTTPConnectionRecycledDelegate(object object, IntPtr method) { }

	public override IAsyncResult BeginInvoke(ConnectionBase conn, AsyncCallback callback, object object) { }

	public override void EndInvoke(IAsyncResult result) { }

	public override void Invoke(ConnectionBase conn) { }

}
