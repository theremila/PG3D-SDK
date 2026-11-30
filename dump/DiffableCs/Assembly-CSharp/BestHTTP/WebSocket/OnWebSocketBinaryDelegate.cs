namespace BestHTTP.WebSocket;

public sealed class OnWebSocketBinaryDelegate : MulticastDelegate
{

	public OnWebSocketBinaryDelegate(object object, IntPtr method) { }

	public override IAsyncResult BeginInvoke(WebSocket webSocket, Byte[] data, AsyncCallback callback, object object) { }

	public override void EndInvoke(IAsyncResult result) { }

	public override void Invoke(WebSocket webSocket, Byte[] data) { }

}
