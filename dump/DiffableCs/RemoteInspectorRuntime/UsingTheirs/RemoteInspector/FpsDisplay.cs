namespace UsingTheirs.RemoteInspector;

internal class FpsDisplay : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class <Start>d__6 : IEnumerator<Object>, IDisposable, IEnumerator
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public FpsDisplay <>4__this; //Field offset: 0x20
		private float <accumulatedTime>5__2; //Field offset: 0x28
		private int <frameCount>5__3; //Field offset: 0x2C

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
		public <Start>d__6(int <>1__state) { }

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

	public Rect displayRect; //Field offset: 0x20
	public int fontSize; //Field offset: 0x30
	public Color fontColor; //Field offset: 0x34
	public string prefix; //Field offset: 0x48
	private float lastFps; //Field offset: 0x50
	private float lastFrameTime; //Field offset: 0x54

	public FpsDisplay() { }

	private void OnGUI() { }

	private IEnumerator Start() { }

}
