//Type is in global namespace

internal sealed class ShareButtonController : PGBehaviour
{
	[CompilerGenerated]
	private sealed class 丕丐丝丂业业与丐丘 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public ShareButtonController <>4__this; //Field offset: 0x20
		public 丟与丐一世丕不七业 screenshotType; //Field offset: 0x28
		private NativeShare <nativeShare>5__2; //Field offset: 0x30
		private Texture2D <screenImage>5__3; //Field offset: 0x38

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
		public 丕丐丝丂业业与丐丘(int <>1__state) { }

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

	public enum 丟与丐一世丕不七业 : int
	{
		None = 0,
		Full = 1,
		Square_Left = 2,
		Square_Center = 3,
		Square_Right = 4,
	}

	[SerializeField]
	internal string _titleKey; //Field offset: 0x50
	[SerializeField]
	internal string _textKey; //Field offset: 0x58
	[SerializeField]
	internal string _linkURL; //Field offset: 0x60
	[SerializeField]
	internal 丟与丐一世丕不七业 _screenshotType; //Field offset: 0x68
	[SerializeField]
	internal List<GameObject> disableOnScreen; //Field offset: 0x70
	[SerializeField]
	internal List<GameObject> enableOnScreen; //Field offset: 0x78
	private Coroutine 丁丌专业上东一丌丌; //Field offset: 0x80

	public ShareButtonController() { }

	public void U_Share() { }

	private Texture2D 丆丗一丞丛七且丗丏(丟与丐一世丕不七业 世丆丘与与上丛丘且) { }

	[IteratorStateMachine(typeof(丕丐丝丂业业与丐丘))]
	private IEnumerator 丏且业与丐七且丘丏(丟与丐一世丕不七业 世丆丘与与上丛丘且) { }

	internal void 丙一丈丞上万丑业丝(string 与下丝丌七丑七世丙, string 丌且丐丁不丛丆丐丞, string 万丆上丗丙七东丞上, 丟与丐一世丕不七业 世丆丘与与上丛丘且) { }

}
