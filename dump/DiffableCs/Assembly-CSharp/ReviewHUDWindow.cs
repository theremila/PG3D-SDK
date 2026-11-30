//Type is in global namespace

internal sealed class ReviewHUDWindow : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class 丒专丌三丅万七丏丟 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public ReviewHUDWindow <>4__this; //Field offset: 0x20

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
		public 丒专丌三丅万七丏丟(int <>1__state) { }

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

	private static ReviewHUDWindow 丑丝丈下下下丁丗丒; //Field offset: 0x0
	internal static bool 三东上业专丆丑三丟; //Field offset: 0x8
	private IDisposable 世丅丘丁丗三丗丄丗; //Field offset: 0x20
	private bool 丙丗上万丒东丙丅丐; //Field offset: 0x28
	[Header("Добавить все звезды в список в их порядке активации при нажатии")]
	public StarReview[] arrStarByOrder; //Field offset: 0x30
	public UIButton btnSendMsg; //Field offset: 0x38
	public int countStarForReview; //Field offset: 0x40
	[Header("Другое")]
	public UIInput inputMsg; //Field offset: 0x48
	private bool 丒业丆丛丆下专丙下; //Field offset: 0x50
	private bool 丗丕丈专与三丙丞下; //Field offset: 0x51
	public UILabel lbTitle5Stars; //Field offset: 0x58
	public GameObject objThanks; //Field offset: 0x60
	public GameObject objWindowEnterMsg; //Field offset: 0x68
	public GameObject objWindowGoToStore; //Field offset: 0x70
	[Header("Окна")]
	public GameObject objWindowRating; //Field offset: 0x78

	public string 丆丝丟七丐丅丟丝三
	{
		 get { } //Length: 44
	}

	public bool 丈业丁丗丙丛丘世一
	{
		 get { } //Length: 5
		 set { } //Length: 4
	}

	internal static ReviewHUDWindow 丒丘丆丒丟丕万东东
	{
		internal get { } //Length: 255
	}

	public ReviewHUDWindow() { }

	private void Awake() { }

	public bool get_NeedShowThanks() { }

	public string get_TitleTextTranslate() { }

	public void OnChangeMsgReview() { }

	public void OnClickClose() { }

	public void OnClickStarRating() { }

	public void OnCloseThanks() { }

	private void OnDestroy() { }

	private void OnEnable() { }

	public void OnSendMsgWithRating() { }

	public void set_NeedShowThanks(bool 丞丟丟上七丗不下丐) { }

	public void ShowWindowRating() { }

	[IteratorStateMachine(typeof(丒专丌三丅万七丏丟))]
	private IEnumerator 丄丘七且丑丏七丁丂() { }

	internal void 丆丐业不七专与丅丛(StarReview 丙不丗丞丗丕专丅丂) { }

	private void 三业三七业与上丏丗() { }

	internal static ReviewHUDWindow 丑下与丕一丈丅丁丛() { }

	private void 丑丒上丝丈丆丂丝下() { }

	private void 且下上丝丅万世世丏() { }

	private void 丕丏丑丂丌一丑丞七() { }

	private void 丕丞一上丟万万下丆() { }

	private void 世丅丕上丌丟世丈七() { }

	private void 丘丑丆丏丂丕丟下丕() { }

	private void 东且万一上与下丟丙(bool 与丏丙万丆丟丅丑上 = true) { }

	private void 丞一专不丘丟丆丟上() { }

	private void 丟丈丝丈丁东且丝丏(bool 世丑业丄东丁世丙丕) { }

}
