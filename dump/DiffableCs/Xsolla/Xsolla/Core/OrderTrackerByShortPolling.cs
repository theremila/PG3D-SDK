namespace Xsolla.Core;

internal class OrderTrackerByShortPolling : OrderTracker
{
	[CompilerGenerated]
	private sealed class <TrackOrderStatus>d__4 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public OrderTrackerByShortPolling <>4__this; //Field offset: 0x20
		private float <timeLimit>5__2; //Field offset: 0x28

		private override object System.Collections.Generic.IEnumerator<System.Object>.Current
		{
			[DebuggerHidden]
			private get { } //Length: 5
		}

		private override object System.Collections.IEnumerator.Current
		{
			[DebuggerHidden]
			private get { } //Length: 5
		}

		[DebuggerHidden]
		public <TrackOrderStatus>d__4(int <>1__state) { }

		private override bool MoveNext() { }

		[DebuggerHidden]
		private override object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

		[DebuggerHidden]
		private override object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private override void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private override void System.IDisposable.Dispose() { }

	}

	private Coroutine checkStatusCoroutine; //Field offset: 0x20

	public OrderTrackerByShortPolling(OrderTrackingData trackingData) { }

	private void HandleError(Error error) { }

	private void HandleOrderDone() { }

	public virtual void Start() { }

	public virtual void Stop() { }

	[IteratorStateMachine(typeof(<TrackOrderStatus>d__4))]
	private IEnumerator TrackOrderStatus() { }

}
