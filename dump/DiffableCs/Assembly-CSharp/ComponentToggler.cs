//Type is in global namespace

internal sealed class ComponentToggler : PGBehaviour
{
	[CompilerGenerated]
	private sealed class 丈丑丆丛丛丝丐专丏 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public ComponentToggler <>4__this; //Field offset: 0x20
		private int <framesLeft>5__2; //Field offset: 0x28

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
		public 丈丑丆丛丛丝丐专丏(int <>1__state) { }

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

	internal enum 业世丒丑丄丄丑丁丘 : int
	{
		None = 0,
		OnAwake = 1,
		OnStart = 2,
		OnEnable = 3,
	}

	public int delyInFrames; //Field offset: 0x50
	public 业世丒丑丄丄丑丁丘 trigger; //Field offset: 0x54
	public List<MonoBehaviour> components; //Field offset: 0x58
	private Coroutine 丞丄丆丏丂业丒一丌; //Field offset: 0x60

	public ComponentToggler() { }

	private void Awake() { }

	private void OnEnable() { }

	private void Start() { }

	public void Toggle() { }

	private void 丁三不丌万三东丌丒() { }

	[IteratorStateMachine(typeof(丈丑丆丛丛丝丐专丏))]
	private IEnumerator 丆不丒丈与丙与丑丂() { }

	private void 丛与丏丙上丙三七丆() { }

}
