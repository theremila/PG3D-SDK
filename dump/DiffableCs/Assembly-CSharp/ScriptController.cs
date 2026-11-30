//Type is in global namespace

internal sealed class ScriptController : PGBehaviour
{
	[CompilerGenerated]
	private sealed class 丏丂丆丕丅不丏世丛 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public ScriptController <>4__this; //Field offset: 0x20
		private Enumerator<ScriptData> <>7__wrap1; //Field offset: 0x28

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
		public 丏丂丆丕丅不丏世丛(int <>1__state) { }

		private override bool MoveNext() { }

		[DebuggerHidden]
		private override object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

		[DebuggerHidden]
		private override object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private override void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private override void System.IDisposable.Dispose() { }

		private void 丛丘万业业七丗丙世() { }

	}

	private const string 丟世专三丁丗丆丌丅; //Field offset: 0x0
	[SerializeField]
	private AudioSource audioSource; //Field offset: 0x50
	[SerializeField]
	private ScriptContainer script; //Field offset: 0x58
	[SerializeField]
	private Text subtitlesText; //Field offset: 0x60
	[Header("Picture settings")]
	[SerializeField]
	private RectTransform rect; //Field offset: 0x68
	[SerializeField]
	private float speed; //Field offset: 0x70
	[SerializeField]
	private GameObject skipButton; //Field offset: 0x78
	private Coroutine 丝一丟一丏丒丏丁丕; //Field offset: 0x80
	private bool 丝与丐且丁丆不丂专; //Field offset: 0x88

	public ScriptController() { }

	public void SkipButton() { }

	private void Start() { }

	private void Update() { }

	private void 七业东丝业与丐丛专() { }

	[IteratorStateMachine(typeof(丏丂丆丕丅不丏世丛))]
	private IEnumerator 丏东丈东丏丒丈专丌() { }

}
