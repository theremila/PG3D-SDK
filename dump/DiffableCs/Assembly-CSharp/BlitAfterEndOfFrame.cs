//Type is in global namespace

public class BlitAfterEndOfFrame : PGBehaviour
{
	[CompilerGenerated]
	private sealed class 丘七丟丂与与丒丟下 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public BlitAfterEndOfFrame <>4__this; //Field offset: 0x20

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
		public 丘七丟丂与与丒丟下(int <>1__state) { }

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

	public static RenderTexture src; //Field offset: 0x0
	public static RenderTexture dest; //Field offset: 0x8
	[SerializeField]
	private Material material; //Field offset: 0x50
	private CommandBuffer 丁七丕丝丄丝丝下三; //Field offset: 0x58

	public BlitAfterEndOfFrame() { }

	[IteratorStateMachine(typeof(丘七丟丂与与丒丟下))]
	public IEnumerator DrawFullScreenQuad() { }

	private void Start() { }

}
