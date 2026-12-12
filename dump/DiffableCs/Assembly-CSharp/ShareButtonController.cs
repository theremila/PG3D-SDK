//Type is in global namespace

internal sealed class ShareButtonController : PGBehaviour
{
	[CompilerGenerated]
	private sealed class 丛丞丏三丙丝丝七且 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public ShareButtonController <>4__this; //Field offset: 0x20
		public 丟丞且丅丐丌一丘丝 screenshotType; //Field offset: 0x28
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
		public 丛丞丏三丙丝丝七且(int <>1__state) { }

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

	public enum 丟丞且丅丐丌一丘丝 : int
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
	internal 丟丞且丅丐丌一丘丝 _screenshotType; //Field offset: 0x68
	[SerializeField]
	internal List<GameObject> disableOnScreen; //Field offset: 0x70
	[SerializeField]
	internal List<GameObject> enableOnScreen; //Field offset: 0x78
	private Coroutine 专万与下专丞丗丟上; //Field offset: 0x80

	public ShareButtonController() { }

	public void U_Share() { }

	[IteratorStateMachine(typeof(丛丞丏三丙丝丝七且))]
	private IEnumerator 下丛七丆上丙丘丌三(丟丞且丅丐丌一丘丝 业东丕丐丂七丙三东) { }

	private Texture2D 丗一丝丂丐丄丙世丌(丟丞且丅丐丌一丘丝 业东丕丐丂七丙三东) { }

	internal void 世丅专与且万丌丗七(string 丘丗七丈丐一丅丗专, string 且丙丞丌丄丌一与业, string 不丙丁丌丝一东丑丌, 丟丞且丅丐丌一丘丝 业东丕丐丂七丙三东) { }

}
