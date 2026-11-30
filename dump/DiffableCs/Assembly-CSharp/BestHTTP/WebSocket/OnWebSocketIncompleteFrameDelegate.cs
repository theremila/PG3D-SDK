namespace BestHTTP.WebSocket;

public sealed class OnWebSocketIncompleteFrameDelegate : MulticastDelegate
{

	public OnWebSocketIncompleteFrameDelegate(object object, IntPtr method) { }

	public override IAsyncResult BeginInvoke(WebSocket webSocket, WebSocketFrameReader frame, AsyncCallback callback, object object) { }

	public override void EndInvoke(IAsyncResult result) { }

	public override void Invoke(WebSocket webSocket, WebSocketFrameReader frame) { }

}
