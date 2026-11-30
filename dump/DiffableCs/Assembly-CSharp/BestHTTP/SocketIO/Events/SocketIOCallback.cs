namespace BestHTTP.SocketIO.Events;

public sealed class SocketIOCallback : MulticastDelegate
{

	public SocketIOCallback(object object, IntPtr method) { }

	public override IAsyncResult BeginInvoke(Socket socket, Packet packet, Object[] args, AsyncCallback callback, object object) { }

	public override void EndInvoke(IAsyncResult result) { }

	public override void Invoke(Socket socket, Packet packet, Object[] args) { }

}
