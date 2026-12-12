//Type is in global namespace

internal sealed class AdsUniversalView : PGBehaviour
{
	[CompilerGenerated]
	private sealed class 丏下不与与丝丄丌万
	{
		public AdsUniversalView <>4__this; //Field offset: 0x10
		public EventHandler onEnterWatching; //Field offset: 0x18
		public EventHandler onExitWatching; //Field offset: 0x20
		public Action callback; //Field offset: 0x28
		public EventHandler<丒业丌丏丒丌三七丘> onEnterIdle; //Field offset: 0x30

		public 丏下不与与丝丄丌万() { }

		internal void 且丟下丏丝世丏下丗(object sender, EventArgs e) { }

		internal void 东丞丕丅七且下丐丏(object sender, 丒业丌丏丒丌三七丘 e) { }

		internal void 丝与丂不与与丏丑丏(object sender, EventArgs e) { }

	}

	[CompilerGenerated]
	private static Action<String> 丒丛世一丂上下东与; //Field offset: 0x0
	[SerializeField]
	private GameObject state_Watch; //Field offset: 0x50
	[SerializeField]
	private GameObject state_CoolDown; //Field offset: 0x58
	[SerializeField]
	private GameObject state_NoAds; //Field offset: 0x60
	[SerializeField]
	private TimerUI nextAdTimer; //Field offset: 0x68
	[SerializeField]
	private ItemListUI itemListView; //Field offset: 0x70
	[SerializeField]
	private List<WidgetLayout> widgetLayouts; //Field offset: 0x78
	[SerializeField]
	private Transform _rewardedVideoParent; //Field offset: 0x80
	private string 丕三丑一丄丅丆专丈; //Field offset: 0x88
	private Action 上丂下丈上丂丗丞与; //Field offset: 0x90
	private ReusableRewardedVideo 一丛专不丐丘专上丄; //Field offset: 0x98
	private bool 丌丒丟丛丑三丞丐丂; //Field offset: 0xA0

	internal static event Action<String> 丒丛世一丂上下东与
	{
		[CompilerGenerated]
		internal add { } //Length: 215
		[CompilerGenerated]
		internal remove { } //Length: 215
	}

	internal ReusableRewardedVideo 丙丆上丝东丙丕丆东
	{
		internal get { } //Length: 441
	}

	public AdsUniversalView() { }

	private void OnDisable() { }

	private void OnEnable() { }

	public void U_WatchAd() { }

	private void Update() { }

	private bool 丁与业业丄不丑丙丞(DateTime 世且七与丗丆不与且, Action 东七下丆且丗东丏丞) { }

	[CompilerGenerated]
	internal static void 丆万不丝一三丁丞丆(Action<String> 丞丟丙丅下万丒丙七) { }

	[CompilerGenerated]
	private void 丆丞丅丈三东东下丅() { }

	private void 丈且丁专丝丑丝东丄(丑业丅丙丟丘丄东七 一丌丒丂丆丗三丂专) { }

	private void 丒丁万丄与丕一专丆() { }

	[CompilerGenerated]
	internal static void 且上丙上丐丞丌不丝(Action<String> 丞丟丙丅下万丒丙七) { }

	internal void 世丅专与且万丌丗七(Transform 丑世下丟不丟业丌三, string 丐丏丅下下专丑丅丝, Action 东七下丆且丗东丏丞) { }

	internal void 世丅专与且万丌丗七(ReusableRewardedVideo 世丏丄丞丗下不一东, string 丐丏丅下下专丑丅丝, Action 东七下丆且丗东丏丞) { }

	internal void 世丅专与且万丌丗七(string 丐丏丅下下专丑丅丝, Action 东七下丆且丗东丏丞) { }

	internal ReusableRewardedVideo 丛且七丄丛丞丝丌丐() { }

}
