namespace Xsolla.Core;

public abstract class OrderTracker
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass5_0
	{
		public OrderTracker <>4__this; //Field offset: 0x10
		public Action onDone; //Field offset: 0x18
		public Action onCancel; //Field offset: 0x20
		public Action<Error> onError; //Field offset: 0x28

		public <>c__DisplayClass5_0() { }

		internal void <CheckOrderStatus>b__0(OrderStatus status) { }

		internal void <CheckOrderStatus>b__1(Error error) { }

	}

	private bool _isCheckInProgress; //Field offset: 0x10
	public readonly OrderTrackingData TrackingData; //Field offset: 0x18

	protected OrderTracker(OrderTrackingData trackingData) { }

	protected void CheckOrderStatus(Action onDone = null, Action onCancel = null, Action<Error> onError = null) { }

	protected static void HandleOrderStatus(string status, Action onDone, Action onCancel) { }

	protected void RemoveSelfFromTracking() { }

	public abstract void Start() { }

	public abstract void Stop() { }

}
