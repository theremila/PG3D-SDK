//Type is in global namespace

internal sealed class VideoPlayerWindow : BannerWindow
{
	[CompilerGenerated]
	private sealed class 下三丂丌三三上丝丏 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public VideoPlayerWindow <>4__this; //Field offset: 0x20
		private float <waitingLimit>5__2; //Field offset: 0x28
		private float <timer>5__3; //Field offset: 0x2C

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
		public 下三丂丌三三上丝丏(int <>1__state) { }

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

	[CompilerGenerated]
	private sealed class 下丙丕丐丞丁丂丕丆 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public VideoPlayerWindow <>4__this; //Field offset: 0x20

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
		public 下丙丕丐丞丁丂丕丆(int <>1__state) { }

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

	internal static VideoPlayerWindow 丒丘丆丒丟丕万东东; //Field offset: 0x0
	[SerializeField]
	private GameObject redirectPanel; //Field offset: 0x1A0
	[SerializeField]
	private GameObject skipButton; //Field offset: 0x1A8
	private int 丅上与且丑不世万业; //Field offset: 0x1B0
	private int 与丈丁丈丑丒丟丕丒; //Field offset: 0x1B4
	private string 丝丈丐丄丅七一三丗; //Field offset: 0x1B8
	private VideoPlayer 丂丌业丛丗丗一丝丛; //Field offset: 0x1C0
	private bool 不丝丛丅丛上与丒且; //Field offset: 0x1C8
	private bool 且丛世丛且丌下丘一; //Field offset: 0x1C9
	private List<GameObject> 上东东丌东丛丝丗丟; //Field offset: 0x1D0

	private static bool 丕丄丌丟丘丙丞上丂
	{
		private get { } //Length: 64
	}

	public VideoPlayerWindow() { }

	protected virtual void Awake() { }

	public void CloseWindow() { }

	public void OnClickVideo() { }

	public virtual void Show() { }

	[IteratorStateMachine(typeof(下三丂丌三三上丝丏))]
	private IEnumerator ShowVideoCoroutine() { }

	[IteratorStateMachine(typeof(下丙丕丐丞丁丂丕丆))]
	private IEnumerator 万专丑丘一丑七丑丄() { }

	private static bool 不丌世丘丂丅丕丙专() { }

	[CompilerGenerated]
	private void 丑三丛丆丐丘万世世(VideoPlayer 与七万丘且上丅丘丌) { }

	private void 专丙丕上七东丛丞丈(VideoPlayer 丂丌业丛丗丗一丝丛) { }

	[CompilerGenerated]
	[DebuggerHidden]
	private void 丘丁东不且丟丕丗丈() { }

}
