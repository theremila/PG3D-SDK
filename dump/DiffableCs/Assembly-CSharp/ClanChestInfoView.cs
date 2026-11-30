//Type is in global namespace

public class ClanChestInfoView : PGBehaviour, 丂下丌万丆下七下且, 丙且丐不丙丐专世丐
{
	[CompilerGenerated]
	private sealed class 丞三专丐世专丗丏丆 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		private WaitForSeconds <waitUpdateTimerCoroutine>5__2; //Field offset: 0x20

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
		public 丞三专丐世专丗丏丆(int <>1__state) { }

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

	private IDisposable 世丅丘丁丗三丗丄丗; //Field offset: 0x50
	private Vector4 丟下丗丙丐丄丛丆丆; //Field offset: 0x58
	private 丅丘东丑丒一丛七丏 丙丆丛东三丏丗丐三; //Field offset: 0x68
	[CompilerGenerated]
	private Action 专丙丌业万丑丐丑七; //Field offset: 0x70
	[SerializeField]
	private UIBasicSprite _chestTexture; //Field offset: 0x78
	[SerializeField]
	private List<GameObject> _progressObjects; //Field offset: 0x80
	[SerializeField]
	private List<UIBasicSprite> _progressSprites; //Field offset: 0x88
	[SerializeField]
	private List<UILabel> _progressLabels; //Field offset: 0x90
	[SerializeField]
	private List<UILabel> _headerLabels; //Field offset: 0x98
	[SerializeField]
	private UIScrollView _scroll; //Field offset: 0xA0
	[SerializeField]
	private UIWrapContent _wrap; //Field offset: 0xA8
	[SerializeField]
	private GameObject _medalsLeftObject; //Field offset: 0xB0
	[SerializeField]
	private UILabel _medalsLeftLabel; //Field offset: 0xB8
	[SerializeField]
	private GameObject _chestOpenedObject; //Field offset: 0xC0
	[Header(">>> parts count labels <<<")]
	[SerializeField]
	private UITable _guaranteedRarityTable; //Field offset: 0xC8
	[SerializeField]
	private UITable _randomRarityTable; //Field offset: 0xD0

	public event Action 专丙丌业万丑丐丑七
	{
		[CompilerGenerated]
		 add { } //Length: 158
		[CompilerGenerated]
		 remove { } //Length: 158
	}

	public override bool 七丆丐丂一业丁与上
	{
		 get { } //Length: 35
	}

	public ClanChestInfoView() { }

	[CompilerGenerated]
	public void add_OnClose(Action 丞丟丟上七丗不下丐) { }

	public override bool get___InterfaceEnabled() { }

	public void Hide() { }

	public override void HideWindow() { }

	private void OnDisable() { }

	private void OnEnable() { }

	[CompilerGenerated]
	public void remove_OnClose(Action 丞丟丟上七丗不下丐) { }

	public void Show(丅丘东丑丒一丛七丏 丏丆一丌专丁丙东丞) { }

	public override void ShowWindow() { }

	public void U_BackRequest() { }

	private void 三丄丕丟丕三业丞丝() { }

	[IteratorStateMachine(typeof(丞三专丐世专丗丏丆))]
	private IEnumerator 丟丛丂万与业三丆且() { }

}
