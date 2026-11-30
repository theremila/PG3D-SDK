namespace BestHTTP.WebSocket;

public sealed class OnWebSocketErrorDelegate : MulticastDelegate
{

	public OnWebSocketErrorDelegate(object object, IntPtr method) { }

	public override IAsyncResult BeginInvoke(WebSocket webSocket, Exception ex, AsyncCallback callback, object object) { }

	public override void EndInvoke(IAsyncResult result) { }

	public override void Invoke(WebSocket webSocket, Exception ex) { }

}
