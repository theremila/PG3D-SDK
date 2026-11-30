//Type is in global namespace

internal sealed class ObjectsActivatorManager : PGBehaviour
{
	[CompilerGenerated]
	private sealed class 丕丂一且不丌上不万 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public ObjectWithDelay effect; //Field offset: 0x20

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
		public 丕丂一且不丌上不万(int <>1__state) { }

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
	private List<ObjectWithDelay> effects; //Field offset: 0x50

	public ObjectsActivatorManager() { }

	[IteratorStateMachine(typeof(丕丂一且不丌上不万))]
	private IEnumerator 丈丛七丛丐不三三不(ObjectWithDelay 丘丄且丌丁丐丝丂丅) { }

	internal void 丟丕丏丟丏丗丈丗丏() { }

}
