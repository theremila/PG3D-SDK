namespace Xsolla.Core.Centrifugo;

internal static class CentrifugoService
{
	[CompilerGenerated]
	private sealed class <DoPing>d__25 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18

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
		public <DoPing>d__25(int <>1__state) { }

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

	private const string Url; //Field offset: 0x0
	private const float PingInterval; //Field offset: 0x0
	private const float TimeoutLimit; //Field offset: 0x0
	private static readonly List<OrderTrackerByCentrifugo> Trackers; //Field offset: 0x0
	private static CentrifugoClient CentrifugoClient; //Field offset: 0x8
	private static MainThreadExecutor MainThreadExecutor; //Field offset: 0x10
	private static Coroutine PingCoroutine; //Field offset: 0x18
	private static float PingCounter; //Field offset: 0x20
	private static float TimeoutCounter; //Field offset: 0x24
	[CompilerGenerated]
	private static Action<OrderStatusData> OrderStatusUpdate; //Field offset: 0x28
	[CompilerGenerated]
	private static Action Error; //Field offset: 0x30
	[CompilerGenerated]
	private static Action Close; //Field offset: 0x38

	public static event Action Close
	{
		[CompilerGenerated]
		 add { } //Length: 242
		[CompilerGenerated]
		 remove { } //Length: 242
	}

	public static event Action Error
	{
		[CompilerGenerated]
		 add { } //Length: 242
		[CompilerGenerated]
		 remove { } //Length: 242
	}

	public static event Action<OrderStatusData> OrderStatusUpdate
	{
		[CompilerGenerated]
		 add { } //Length: 261
		[CompilerGenerated]
		 remove { } //Length: 261
	}

	private static CentrifugoService() { }

	[CompilerGenerated]
	public static void add_Close(Action value) { }

	[CompilerGenerated]
	public static void add_Error(Action value) { }

	[CompilerGenerated]
	public static void add_OrderStatusUpdate(Action<OrderStatusData> value) { }

	public static void AddTracker(OrderTrackerByCentrifugo tracker) { }

	private static void CreateCentrifugoClient() { }

	[IteratorStateMachine(typeof(<DoPing>d__25))]
	private static IEnumerator DoPing() { }

	private static void OnCentrifugoClosed(string reason) { }

	private static void OnCentrifugoError(string message, Exception exception) { }

	private static void OnCentrifugoMessageReceived(string message) { }

	[CompilerGenerated]
	public static void remove_Close(Action value) { }

	[CompilerGenerated]
	public static void remove_Error(Action value) { }

	[CompilerGenerated]
	public static void remove_OrderStatusUpdate(Action<OrderStatusData> value) { }

	public static void RemoveTracker(OrderTrackerByCentrifugo tracker) { }

	private static void TerminateCentrifugoClient() { }

	private static OrderStatusData TryParseOrderStatusData(string message) { }

}
