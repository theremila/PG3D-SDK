namespace BestHTTP.WebSocket;

public sealed class OnWebSocketMessageDelegate : MulticastDelegate
{

	public OnWebSocketMessageDelegate(object object, IntPtr method) { }

	public override IAsyncResult BeginInvoke(WebSocket webSocket, string message, AsyncCallback callback, object object) { }

	public override void EndInvoke(IAsyncResult result) { }

	public override void Invoke(WebSocket webSocket, string message) { }

}
