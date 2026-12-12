//Type is in global namespace

public sealed class RewardWindowBase : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class 业丛丁七丑三与丄七 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public RewardWindowBase <>4__this; //Field offset: 0x20
		private int <i>5__2; //Field offset: 0x28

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
		public 业丛丁七丑三与丄七(int <>1__state) { }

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
	private static Action 业丛丁业丛三上且丞; //Field offset: 0x0
	private const string 业下下丛丙下丌丆丌; //Field offset: 0x0
	public bool ShowLoginsButton; //Field offset: 0x20
	public GameObject connectToSocialContainer; //Field offset: 0x28
	public List<UILabel> connectToSocial; //Field offset: 0x30
	public UIWidget containerWidget; //Field offset: 0x38
	public float widgetExpanded; //Field offset: 0x40
	public float widgetCollapsed; //Field offset: 0x44
	public float widgetNoConnectToSocial; //Field offset: 0x48
	public UIButton facebook; //Field offset: 0x50
	public UIButton twitter; //Field offset: 0x58
	public UIButton continueButton; //Field offset: 0x60
	public UIButton hideButton; //Field offset: 0x68
	public UIButton facebookNoReward; //Field offset: 0x70
	public UIButton twitterNoReward; //Field offset: 0x78
	public UIButton continueAndShare; //Field offset: 0x80
	public UIButton collect; //Field offset: 0x88
	public UIButton collectAndShare; //Field offset: 0x90
	public UIGrid innerGrid; //Field offset: 0x98
	public ToggleButton share; //Field offset: 0xA0
	public GameObject shareContainer; //Field offset: 0xA8
	public bool shouldHideExpGui; //Field offset: 0xB0
	public GameObject soundsController; //Field offset: 0xB8
	[Header("Not Connected")]
	public Vector3 continue_NotConnected; //Field offset: 0xC0
	[Header("Not Connected")]
	public Vector3 facebook_NotConnected; //Field offset: 0xCC
	[Header("Not Connected")]
	public Vector3 twitter_NotConnected; //Field offset: 0xD8
	[Header("Twitter Connected")]
	public Vector3 continue_TwiiterConnected; //Field offset: 0xE4
	[Header("Twitter Connected")]
	public Vector3 facebook_TwiiterConnected; //Field offset: 0xF0
	[Header("Facebook Connected")]
	public Vector3 continue_FacebookConnected; //Field offset: 0xFC
	[Header("Facebook Connected")]
	public Vector3 twitter_FacebookConnected; //Field offset: 0x108
	[Header("All Connected")]
	public Vector3 continue_AllConnected; //Field offset: 0x114
	public Action shareAction; //Field offset: 0x120
	public Action customHide; //Field offset: 0x128
	[CompilerGenerated]
	private Func<String> <专七丞丘丂丗丝丞七>k__BackingField; //Field offset: 0x130
	[CompilerGenerated]
	private bool <下三三丕丘丄丐丌一>k__BackingField; //Field offset: 0x138
	private bool 丄下与丏丄丗万丐丆; //Field offset: 0x139
	[CompilerGenerated]
	private string <一不丕一一丄丛与丝>k__BackingField; //Field offset: 0x140
	[HideInInspector]
	public Animator animatorLevel; //Field offset: 0x148
	private IDisposable 专上业且专丐专一丄; //Field offset: 0x150
	private float 丘丄不上丅丌丌丟丟; //Field offset: 0x158
	private 与丒东专上与上丗下 丈且丗丘丙丙丆专丞; //Field offset: 0x15C
	private 与丒东专上与上丗下 专丛丗丏丏丘丝丟丙; //Field offset: 0x160

	internal static event Action 业丛丁业丛三上且丞
	{
		[CompilerGenerated]
		internal add { } //Length: 180
		[CompilerGenerated]
		internal remove { } //Length: 180
	}

	public bool 一世丅东丏下丄七丅
	{
		 get { } //Length: 8
		 set { } //Length: 7
	}

	internal 与丒东专上与上丗下 万下丗不专丒东丛丛
	{
		internal set { } //Length: 13
	}

	public Func<String> 下七丏丆丄上丑丅下
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 19
	}

	private string 丏丟下七与三上丞丏
	{
		private get { } //Length: 114
	}

	internal 与丒东专上与上丗下 丒丒丁世丘东丞专丄
	{
		internal get { } //Length: 7
		internal set { } //Length: 7
	}

	public bool 专一不丅丆丕丐丘丘
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 7
	}

	internal 与丒东专上与上丗下 丕丟丒丁丛丄丕下三
	{
		internal get { } //Length: 7
		internal set { } //Length: 7
	}

	public string 丙且专丏东丕丟七丞
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 19
	}

	public RewardWindowBase() { }

	private void Awake() { }

	public bool get_CollectOnlyNoShare() { }

	[CompilerGenerated]
	public string get_EventTitle() { }

	[CompilerGenerated]
	public bool get_HasReward() { }

	[CompilerGenerated]
	public Func<String> get_twitterStatus() { }

	public void HandleContinueButton() { }

	public void HandleContinueButtonNoHide() { }

	public void HandleFacebookButton() { }

	public void HandleShareToggle(UIToggle 丒丐丕三丌丛丂一七) { }

	public void HandleTwitterButton() { }

	public void Hide() { }

	private void OnDestroy() { }

	private void OnDisable() { }

	private void OnEnable() { }

	public void set_CollectOnlyNoShare(bool 丞丟丙丅下万丒丙七) { }

	[CompilerGenerated]
	public void set_EventTitle(string 丞丟丙丅下万丒丙七) { }

	[CompilerGenerated]
	public void set_HasReward(bool 丞丟丙丅下万丒丙七) { }

	[CompilerGenerated]
	public void set_twitterStatus(Func<String> 丞丟丙丅下万丒丙七) { }

	public void ShowAuthorizationFailed() { }

	public void ShowAuthorizationSucceded() { }

	private void Start() { }

	public void StartCoinsStarterAnimation() { }

	public void StartGemsStarterAnimation() { }

	private void Update() { }

	[CompilerGenerated]
	internal static void 丂三与丙丈业丏丄丅(Action 丞丟丙丅下万丒丙七) { }

	internal void 万不丈丄且丘下丂丏(与丒东专上与上丗下 丞丟丙丅下万丒丙七) { }

	[CompilerGenerated]
	private void 丈七丘丆世丂丞丑丁() { }

	[CompilerGenerated]
	internal static void 丌丂丙丑东三丈与丞(Action 丞丟丙丅下万丒丙七) { }

	internal void 丌且丙丏万东东丘三(与丒东专上与上丗下 丞丟丙丅下万丒丙七) { }

	[CompilerGenerated]
	private void 不丕丅且丙上三一丑() { }

	private void 与丕丁且丏丕丄万丞() { }

	[CompilerGenerated]
	private void 丐万丈丞世丈三丐丙() { }

	private bool 专丌丏一七丕丑丂与() { }

	private string 丗万丁丒丈丗丙丌丂() { }

	private void 且万丄上丟世丅东丑() { }

	internal 与丒东专上与上丗下 世万业世丕丝丝丅丏() { }

	[CompilerGenerated]
	private void 世上业业丌与丕丗不() { }

	[CompilerGenerated]
	private void 丙丛丝丞丕丈丘丞丂() { }

	private void 业万丟丞丂东万丒丐(bool 丘丂丌不丝丅世万丁) { }

	private bool 业且丏丕东丝丘专丒() { }

	internal void 东丟丆丏上且业丌丒(与丒东专上与上丗下 丞丟丙丅下万丒丙七) { }

	private void 丝业丅业丂上专丝丆() { }

	internal 与丒东专上与上丗下 丞丘丙丑丙与丝丛东() { }

	[IteratorStateMachine(typeof(业丛丁七丑三与丄七))]
	private IEnumerator 丟专专丑与丑下丈丝() { }

}
