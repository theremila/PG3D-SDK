namespace Xsolla.Core;

internal static class OrderStatusCache
{
	[CompilerGenerated]
	private sealed class <PerformSuccess>d__4 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public Action<OrderStatus> callback; //Field offset: 0x20
		public OrderStatus status; //Field offset: 0x28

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
		public <PerformSuccess>d__4(int <>1__state) { }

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

	private static readonly Dictionary<Int32, OrderStatus> Items; //Field offset: 0x0

	private static OrderStatusCache() { }

	private static OrderStatus GetCompleted(int orderId) { }

	[IteratorStateMachine(typeof(<PerformSuccess>d__4))]
	private static IEnumerator PerformSuccess(OrderStatus status, Action<OrderStatus> callback) { }

	public static bool TryPerform(int orderId, Action<OrderStatus> callback) { }

	public static void UpdateStatus(OrderStatus orderStatus) { }

}
