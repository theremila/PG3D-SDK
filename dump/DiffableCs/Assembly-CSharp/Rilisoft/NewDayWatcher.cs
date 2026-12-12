namespace Rilisoft;

internal sealed class NewDayWatcher : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class 丝丕丆三丅上七丛丌 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public CancellationToken cancellationToken; //Field offset: 0x20
		public NewDayWatcher <>4__this; //Field offset: 0x28
		private WaitForSecondsRealtime <secondsRealtime>5__2; //Field offset: 0x30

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
		public 丝丕丆三丅上七丛丌(int <>1__state) { }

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

	private CancellationTokenSource 丌业七丂丐丆不丂丏; //Field offset: 0x20
	private Nullable<DateTime> 丈专且一专不三丛丟; //Field offset: 0x28
	[CompilerGenerated]
	private EventHandler 丏专七丈三三不丛东; //Field offset: 0x38

	internal event EventHandler 丏专七丈三三不丛东
	{
		[CompilerGenerated]
		internal add { } //Length: 158
		[CompilerGenerated]
		internal remove { } //Length: 158
	}

	public NewDayWatcher() { }

	private void OnDisable() { }

	private void OnEnable() { }

	private void Start() { }

	[CompilerGenerated]
	internal void 万丙丆七丆专丏三丟(EventHandler 丞丟丙丅下万丒丙七) { }

	[CompilerGenerated]
	internal void 三丘丌丗丐丐丗丄不(EventHandler 丞丟丙丅下万丒丙七) { }

	[IteratorStateMachine(typeof(丝丕丆三丅上七丛丌))]
	private IEnumerator 丝丐东丙且与丈丄丄(CancellationToken 丝世丄三丅下七丙上) { }

}
