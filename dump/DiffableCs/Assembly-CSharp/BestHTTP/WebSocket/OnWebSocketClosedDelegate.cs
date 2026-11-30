namespace BestHTTP.WebSocket;

public sealed class OnWebSocketClosedDelegate : MulticastDelegate
{

	public OnWebSocketClosedDelegate(object object, IntPtr method) { }

	public override IAsyncResult BeginInvoke(WebSocket webSocket, ushort code, string message, AsyncCallback callback, object object) { }

	public override void EndInvoke(IAsyncResult result) { }

	public override void Invoke(WebSocket webSocket, ushort code, string message) { }

}
