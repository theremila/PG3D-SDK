//Type is in global namespace

internal sealed class BlinkerBehavior : PGBehaviour
{
	[CompilerGenerated]
	private sealed class 丕丘丆丗丆三丑丈万 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public BlinkerBehavior <>4__this; //Field offset: 0x20
		public float timeToDestruction; //Field offset: 0x28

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
		public 丕丘丆丗丆三丑丈万(int <>1__state) { }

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
	private Renderer[] renderers; //Field offset: 0x50
	[SerializeField]
	private float minFrequency; //Field offset: 0x58
	[SerializeField]
	private float maxFrequency; //Field offset: 0x5C
	[SerializeField]
	private float timeToBlinkStart; //Field offset: 0x60
	private float 丆丒丂上丌万丟丗丗; //Field offset: 0x64
	public float frequency; //Field offset: 0x68
	private Coroutine 业专丌丕丄世丂丅丁; //Field offset: 0x70

	public BlinkerBehavior() { }

	private void OnDestroy() { }

	public void StartBlink(float 丄东丙专与不丅丆丕) { }

	private void 丅丐万丕丞丅丐世丕() { }

	[IteratorStateMachine(typeof(丕丘丆丗丆三丑丈万))]
	private IEnumerator 丐与丘丞丄丟业三且(float 丄东丙专与不丅丆丕) { }

	private void 业下丆丈下专丟丞丑(float 专丈且七世丐不三丕) { }

}
