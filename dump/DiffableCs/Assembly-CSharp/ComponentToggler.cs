//Type is in global namespace

internal sealed class ComponentToggler : PGBehaviour
{
	[CompilerGenerated]
	private sealed class 与丅丂东丁丟丑丌丞 : IEnumerator<Object>, IEnumerator, IDisposable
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
		public 与丅丂东丁丟丑丌丞(int <>1__state) { }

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

	internal enum 丒七丕丛不丄三下丌 : int
	{
		None = 0,
		OnAwake = 1,
		OnStart = 2,
		OnEnable = 3,
	}

	public int delyInFrames; //Field offset: 0x50
	public 丒七丕丛不丄三下丌 trigger; //Field offset: 0x54
	public List<MonoBehaviour> components; //Field offset: 0x58
	private Coroutine 丙且万丘不上丑七丝; //Field offset: 0x60

	public ComponentToggler() { }

	private void Awake() { }

	private void OnEnable() { }

	private void Start() { }

	public void Toggle() { }

	private void 丂丑上专丞丘且七一() { }

	private void 丒丘丞且丏丏丞丆专() { }

	[IteratorStateMachine(typeof(与丅丂东丁丟丑丌丞))]
	private IEnumerator 丗七丗东七丞且丂上() { }

}
