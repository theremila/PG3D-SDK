namespace BestHTTP.ServerSentEvents;

public sealed class OnStateChangedDelegate : MulticastDelegate
{

	public OnStateChangedDelegate(object object, IntPtr method) { }

	public override IAsyncResult BeginInvoke(EventSource eventSource, States oldState, States newState, AsyncCallback callback, object object) { }

	public override void EndInvoke(IAsyncResult result) { }

	public override void Invoke(EventSource eventSource, States oldState, States newState) { }

}
