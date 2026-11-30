namespace BestHTTP.ServerSentEvents;

public sealed class OnEventDelegate : MulticastDelegate
{

	public OnEventDelegate(object object, IntPtr method) { }

	public override IAsyncResult BeginInvoke(EventSource eventSource, Message message, AsyncCallback callback, object object) { }

	public override void EndInvoke(IAsyncResult result) { }

	public override void Invoke(EventSource eventSource, Message message) { }

}
