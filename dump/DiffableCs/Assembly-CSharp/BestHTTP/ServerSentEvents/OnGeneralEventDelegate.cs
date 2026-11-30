namespace BestHTTP.ServerSentEvents;

public sealed class OnGeneralEventDelegate : MulticastDelegate
{

	public OnGeneralEventDelegate(object object, IntPtr method) { }

	public override IAsyncResult BeginInvoke(EventSource eventSource, AsyncCallback callback, object object) { }

	public override void EndInvoke(IAsyncResult result) { }

	public override void Invoke(EventSource eventSource) { }

}
