//Type is in global namespace

internal sealed class BlinkerBehavior : PGBehaviour
{
	[CompilerGenerated]
	private sealed class 业丗丌上三丈七丄丑 : IEnumerator<Object>, IEnumerator, IDisposable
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
		public 业丗丌上三丈七丄丑(int <>1__state) { }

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
	private float 上丆丗丙丐丘丅丄丈; //Field offset: 0x64
	public float frequency; //Field offset: 0x68
	private Coroutine 丞丘丌丆丞丈下一专; //Field offset: 0x70

	public BlinkerBehavior() { }

	private void OnDestroy() { }

	public void StartBlink(float 且丅世丛丂丄丏丈丙) { }

	private void 三丆丁丒与下上丑丌() { }

	[IteratorStateMachine(typeof(业丗丌上三丈七丄丑))]
	private IEnumerator 且丕丝与丕丞丙专丌(float 且丅世丛丂丄丏丈丙) { }

	private void 业丆丗丒三丌七万丏(float 丛一丑三一下丌世与) { }

}
