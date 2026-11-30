namespace BestHTTP.ServerSentEvents;

public sealed class OnErrorDelegate : MulticastDelegate
{

	public OnErrorDelegate(object object, IntPtr method) { }

	public override IAsyncResult BeginInvoke(EventSource eventSource, string error, AsyncCallback callback, object object) { }

	public override void EndInvoke(IAsyncResult result) { }

	public override void Invoke(EventSource eventSource, string error) { }

}
