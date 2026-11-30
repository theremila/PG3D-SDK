//Type is in global namespace

public class XsollaBrowserTaskManager : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class <MainThreadActionsCoroutine>d__3 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public XsollaBrowserTaskManager <>4__this; //Field offset: 0x20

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
		public <MainThreadActionsCoroutine>d__3(int <>1__state) { }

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

	private readonly ConcurrentQueue<Action> tasks; //Field offset: 0x20

	public XsollaBrowserTaskManager() { }

	[CompilerGenerated]
	private bool <MainThreadActionsCoroutine>b__3_0() { }

	public ConcurrentQueue<Action> GetTasks() { }

	[IteratorStateMachine(typeof(<MainThreadActionsCoroutine>d__3))]
	private IEnumerator MainThreadActionsCoroutine() { }

	private void OnDestroy() { }

	private void Start() { }

}
