//Type is in global namespace

public sealed class RewardWindowBase : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class 丄一丟丂丅丅丑一丐 : IEnumerator<Object>, IEnumerator, IDisposable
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
		public 丄一丟丂丅丅丑一丐(int <>1__state) { }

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
	private static Action 丝丌丄丏世不丑丝丕; //Field offset: 0x0
	private const string 丑与丙专万丕且丅丛; //Field offset: 0x0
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
	private Func<String> <丅丒丅丌丑丈一业世>k__BackingField; //Field offset: 0x130
	[CompilerGenerated]
	private bool <丛丗丙丂三与七丙丒>k__BackingField; //Field offset: 0x138
	private bool 丑丛丐丞丗丘丌丅丁; //Field offset: 0x139
	[CompilerGenerated]
	private string <丆丁与且东丆丁万丌>k__BackingField; //Field offset: 0x140
	[HideInInspector]
	public Animator animatorLevel; //Field offset: 0x148
	private IDisposable 世丅丘丁丗三丗丄丗; //Field offset: 0x150
	private float 专丟丑丟丆丆丗且世; //Field offset: 0x158
	private 丒丄丄一丁七丘丕丟 丙三丘丟万丈丟丟且; //Field offset: 0x15C
	private 丒丄丄一丁七丘丕丟 三丑不丐下世丂丞不; //Field offset: 0x160

	internal static event Action 丝丌丄丏世不丑丝丕
	{
		[CompilerGenerated]
		internal add { } //Length: 180
		[CompilerGenerated]
		internal remove { } //Length: 180
	}

	public bool 丂丝七三丁与丐丈东
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 7
	}

	internal 丒丄丄一丁七丘丕丟 丅丘专丝丈丅与丘丐
	{
		internal get { } //Length: 7
		internal set { } //Length: 7
	}

	public bool 丆丝不东业丗丁丟丕
	{
		 get { } //Length: 8
		 set { } //Length: 7
	}

	private string 与七丞世丄丟丝丒东
	{
		private get { } //Length: 114
	}

	internal 丒丄丄一丁七丘丕丟 与丝丞丅东丆专丅丏
	{
		internal set { } //Length: 13
	}

	internal 丒丄丄一丁七丘丕丟 丗丆业三丄丆丈世丕
	{
		internal get { } //Length: 7
		internal set { } //Length: 7
	}

	public string 丞七七丟上丗丅业不
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 19
	}

	public Func<String> 丟丛上丛丁丒且东下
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

	public void HandleShareToggle(UIToggle 丛上一世丂丄不丛丐) { }

	public void HandleTwitterButton() { }

	public void Hide() { }

	private void OnDestroy() { }

	private void OnDisable() { }

	private void OnEnable() { }

	public void set_CollectOnlyNoShare(bool 丞丟丟上七丗不下丐) { }

	[CompilerGenerated]
	public void set_EventTitle(string 丞丟丟上七丗不下丐) { }

	[CompilerGenerated]
	public void set_HasReward(bool 丞丟丟上七丗不下丐) { }

	[CompilerGenerated]
	public void set_twitterStatus(Func<String> 丞丟丟上七丗不下丐) { }

	public void ShowAuthorizationFailed() { }

	public void ShowAuthorizationSucceded() { }

	private void Start() { }

	public void StartCoinsStarterAnimation() { }

	public void StartGemsStarterAnimation() { }

	private void Update() { }

	internal 丒丄丄一丁七丘丕丟 一丞世丛丄业世丒丙() { }

	private bool 丄下丞丙不丆丞三丞() { }

	private void 丆万丈丘丌丏丐丞丏(bool 丏丝丆丞万丛三丅丙) { }

	[IteratorStateMachine(typeof(丄一丟丂丅丅丑一丐))]
	private IEnumerator 丆丛丅万业万世丄丗() { }

	internal void 三丝丄东丄丈丅丌丝(丒丄丄一丁七丘丕丟 丞丟丟上七丗不下丐) { }

	[CompilerGenerated]
	private void 下丌丒世丐上丗专丐() { }

	[CompilerGenerated]
	internal static void 丐东丘丁丆丅丐丕丅(Action 丞丟丟上七丗不下丐) { }

	[CompilerGenerated]
	internal static void 丒与丏丐丆丞丐下与(Action 丞丟丟上七丗不下丐) { }

	internal void 专丌与与与上万丏丟(丒丄丄一丁七丘丕丟 丞丟丟上七丗不下丐) { }

	internal 丒丄丄一丁七丘丕丟 专且东丌东丌丟丘不() { }

	private void 丙不丞丑丛丆七丝丙() { }

	internal void 丙丘丗与专不丗丅三(丒丄丄一丁七丘丕丟 丞丟丟上七丗不下丐) { }

	[CompilerGenerated]
	private void 丙丞丗丈与下丐丘丕() { }

	private void 丝丐不丘丏丁丕且丙() { }

	private string 丝专丗不丌不与丟丌() { }

	[CompilerGenerated]
	private void 丞丁丄三丗丟且丌专() { }

	private void 丞丂丗且东丈上丑丘() { }

	private bool 丞丐丁上丒丟丅丈丝() { }

	[CompilerGenerated]
	private void 丟丌东不丞一七且且() { }

	[CompilerGenerated]
	private void 丟与东丘不丘丛三专() { }

}
