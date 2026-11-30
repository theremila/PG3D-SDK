//Type is in global namespace

internal sealed class AdsUniversalView : PGBehaviour
{
	[CompilerGenerated]
	private sealed class 下丅东丕丟丈丁丘丒
	{
		public AdsUniversalView <>4__this; //Field offset: 0x10
		public EventHandler onEnterWatching; //Field offset: 0x18
		public EventHandler onExitWatching; //Field offset: 0x20
		public Action callback; //Field offset: 0x28
		public EventHandler<丛东丙下丏丂丑丁下> onEnterIdle; //Field offset: 0x30

		public 下丅东丕丟丈丁丘丒() { }

		internal void 丆丏丐东东丞世丗丕(object sender, EventArgs e) { }

		internal void 丆业世丐丁七丘七丈(object sender, EventArgs e) { }

		internal void 丙下不丐三专丄丘丈(object sender, 丛东丙下丏丂丑丁下 e) { }

	}

	[CompilerGenerated]
	private static Action<String> 丛一东丂丁丘七丅与; //Field offset: 0x0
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
	private string 万丏丛丑丒丌业世丝; //Field offset: 0x88
	private Action 三丐东丙丛丐丙万且; //Field offset: 0x90
	private ReusableRewardedVideo 世上丆万丕丝且万丌; //Field offset: 0x98
	private bool 丁丙三丁丑三七丆且; //Field offset: 0xA0

	internal static event Action<String> 丛一东丂丁丘七丅与
	{
		[CompilerGenerated]
		internal add { } //Length: 215
		[CompilerGenerated]
		internal remove { } //Length: 215
	}

	internal ReusableRewardedVideo 丑不上丅丑丆一不三
	{
		internal get { } //Length: 441
	}

	public AdsUniversalView() { }

	private void OnDisable() { }

	private void OnEnable() { }

	public void U_WatchAd() { }

	private void Update() { }

	private void 七丕丏丁不丙业丙丛(丕专丑丞不世丑丟丕 丕不丁丂丌丘丐丗丈) { }

	private void 三丄丕丟丕三业丞丝() { }

	private bool 不丞丘丘丞丐丁丐且(DateTime 丅世丕丛丝不且丒丝, Action 丑一丁丒丈丂丕丛丘) { }

	[CompilerGenerated]
	internal static void 专丏丆丗丗丘专丑丑(Action<String> 丞丟丟上七丗不下丐) { }

	[CompilerGenerated]
	internal static void 丘下不丝专丅业丕丞(Action<String> 丞丟丟上七丗不下丐) { }

	internal void 丙一丈丞上万丑业丝(Transform 业丅一丝不世专丟丙, string 与专丛业上丕丄丛丑, Action 丑一丁丒丈丂丕丛丘) { }

	internal void 丙一丈丞上万丑业丝(ReusableRewardedVideo 下丂丟丝上丘业丛丞, string 与专丛业上丕丄丛丑, Action 丑一丁丒丈丂丕丛丘) { }

	internal void 丙一丈丞上万丑业丝(string 与专丛业上丕丄丛丑, Action 丑一丁丒丈丂丕丛丘) { }

	internal ReusableRewardedVideo 业世七下丄三丑专丒() { }

	[CompilerGenerated]
	private void 丝且万丘丞丒丘丈且() { }

}
