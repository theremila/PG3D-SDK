//Type is in global namespace

internal sealed class DelayedEnable : PGBehaviour
{
	[CompilerGenerated]
	private sealed class 丝丏丌丛业丌上丁丗 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public DelayedEnable <>4__this; //Field offset: 0x20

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
		public 丝丏丌丛业丌上丁丗(int <>1__state) { }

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

	[SerializeField]
	private Behaviour target; //Field offset: 0x50
	[SerializeField]
	private float delay; //Field offset: 0x58

	public DelayedEnable() { }

	private void Start() { }

	[IteratorStateMachine(typeof(丝丏丌丛业丌上丁丗))]
	private IEnumerator 丏丏丞丄丘丆与一丝() { }

}
