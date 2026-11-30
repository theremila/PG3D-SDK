namespace PGCompany;

internal sealed class ClanLootBoxInfoUI : StorePromotionInfoUIAbstract
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<丂七丙丟丛东丄丑丑, Boolean> <>9__62_0; //Field offset: 0x8
		public static Predicate<丆东丛万七一丗与七> <>9__68_1; //Field offset: 0x10
		public static Predicate<丆东丛万七一丗与七> <>9__68_2; //Field offset: 0x18
		public static Predicate<丆东丛万七一丗与七> <>9__71_0; //Field offset: 0x20
		public static Predicate<丆东丛万七一丗与七> <>9__71_1; //Field offset: 0x28
		public static Predicate<丆东丛万七一丗与七> <>9__71_2; //Field offset: 0x30
		public static Predicate<丆东丛万七一丗与七> <>9__71_3; //Field offset: 0x38
		public static Predicate<丆东丛万七一丗与七> <>9__71_4; //Field offset: 0x40
		public static Func<丆东丛万七一丗与七, 丛专丛丐丒丝丛三一> <>9__71_7; //Field offset: 0x48
		public static Func<丆东丛万七一丗与七, 丛专丛丐丒丝丛三一> <>9__71_8; //Field offset: 0x50
		public static Predicate<丝万专丙丈上丏丞上> <>9__74_1; //Field offset: 0x58
		public static Predicate<上丏丅东业丒三万丄> <>9__74_0; //Field offset: 0x60

		private static <>c() { }

		public <>c() { }

		internal bool 一丑东丌丞丄且丌丟(丆东丛万七一丗与七 i) { }

		internal bool 丁丆丘丑丂万专东东(丆东丛万七一丗与七 i) { }

		internal bool 丁丛丒七丘丅丐丈万(丆东丛万七一丗与七 i) { }

		internal bool 丈丕丕丘丐专丐丒东(丆东丛万七一丗与七 item) { }

		internal bool 丈丘丞丐万业丌世不(丂七丙丟丛东丄丑丑 x) { }

		internal 丛专丛丐丒丝丛三一 下丟世丁与丞丕丂不(丆东丛万七一丗与七 i) { }

		internal bool 不三东丐丅丄万丟丞(丝万专丙丈上丏丞上 prop) { }

		internal bool 丗丕下丞三下丟不三(丆东丛万七一丗与七 i) { }

		internal bool 丙丛丒丞丒丐且一丞(丆东丛万七一丗与七 item) { }

		internal bool 丛丕丕丞丈世上丞丗(上丏丅东业丒三万丄 item) { }

		internal 丛专丛丐丒丝丛三一 东丈东丆丂丆丏丐丘(丆东丛万七一丗与七 i) { }

		internal bool 丝丅七不东三丆丅业(丆东丛万七一丗与七 i) { }

	}

	public struct SlotLabelConfig
	{
		public 丟丌七丏丐上丆丒丘 slot; //Field offset: 0x0
		public UILabel label; //Field offset: 0x8
		public ClanLootBoxInfoUICategoryButton button; //Field offset: 0x10
		public string currencyId; //Field offset: 0x18
		public GameObject obj; //Field offset: 0x20

		internal string CountText
		{
			internal set { } //Length: 129
		}

		internal void set_CountText(string 丞丟丟上七丗不下丐) { }

	}

	[CompilerGenerated]
	private sealed class 丅不丘且丁丈丄上下
	{
		public 丆东丛万七一丗与七 item; //Field offset: 0x10

		public 丅不丘且丁丈丄上下() { }

		internal bool 丈三丑丈丑业丈与一(UIWidget i) { }

	}

	[CompilerGenerated]
	private sealed class 丅丙下一丁东丈丂丏
	{
		public 丛专丛丐丒丝丛三一 myDivision; //Field offset: 0x10

		public 丅丙下一丁东丈丂丏() { }

		internal bool 东丗丑丁丌丅丘上丆(丆东丛万七一丗与七 i) { }

		internal bool 丝七万丘丆丞专七丛(丆东丛万七一丗与七 i) { }

	}

	[CompilerGenerated]
	private sealed class 丆一东上丁万一丈下
	{
		public KeyValuePair<丟丌七丏丐上丆丒丘, Int32> pair; //Field offset: 0x10

		public 丆一东上丁万一丈下() { }

		internal bool 上业且丅万丑且业与(SlotLabelConfig x) { }

	}

	[CompilerGenerated]
	private sealed class 丏下丁世东丐万丗东
	{
		public DivisionConfig currentDivision; //Field offset: 0x10
		public Predicate<SlotLabelConfig> <>9__0; //Field offset: 0x18

		public 丏下丁世东丐万丗东() { }

		internal bool 丑与丛丏下一万丑丟(SlotLabelConfig x) { }

	}

	[CompilerGenerated]
	private sealed class 丗丝丕三丙三专丝与 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public ClanLootBoxInfoUI <>4__this; //Field offset: 0x20
		public 丂七丙丟丛东丄丑丑 promotionPrice; //Field offset: 0x28
		private int <points>5__2; //Field offset: 0x68
		private int <superPrice>5__3; //Field offset: 0x6C
		private int <superCount>5__4; //Field offset: 0x70
		private float <timer>5__5; //Field offset: 0x74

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
		public 丗丝丕三丙三专丝与(int <>1__state) { }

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
	private sealed class 丙丒万丗丟丄丝丐三
	{
		public bool isGift; //Field offset: 0x10
		public ClanLootBoxInfoUI <>4__this; //Field offset: 0x18

		public 丙丒万丗丟丄丝丐三() { }

		internal bool 丐丕丁丈丌丝丆丅丌(丆东丛万七一丗与七 i) { }

		internal bool 丗下丐丟丂丑丒丆三(丗丙丛一东丌三丁世 item) { }

		internal bool 丛专且与上丕丝丞上(丆东丛万七一丗与七 i) { }

	}

	internal static bool 下丙丘东丝丗且且三; //Field offset: 0x0
	[SerializeField]
	private UILabel _titleLabel; //Field offset: 0x88
	[SerializeField]
	private UILabel _progressLabel; //Field offset: 0x90
	[SerializeField]
	private UILabel _progressIncreaseLabel; //Field offset: 0x98
	[SerializeField]
	private UILabel _warchestTextLabel; //Field offset: 0xA0
	[SerializeField]
	private UILabel _giftchestTextLabel; //Field offset: 0xA8
	[SerializeField]
	private UISprite _progressFill; //Field offset: 0xB0
	[SerializeField]
	private UISprite _progressFillBack; //Field offset: 0xB8
	[SerializeField]
	private UISprite _progressFillBuff; //Field offset: 0xC0
	[SerializeField]
	private UISprite _superchestProgressFill; //Field offset: 0xC8
	[SerializeField]
	private UILabel _superchestProgressLabel; //Field offset: 0xD0
	[SerializeField]
	private UITextureMasked _chestIcon; //Field offset: 0xD8
	[SerializeField]
	private GameObject _scrollContainer; //Field offset: 0xE0
	[SerializeField]
	private GameObject _bottom; //Field offset: 0xE8
	[SerializeField]
	private GameObject _progressIncreaseGlow; //Field offset: 0xF0
	[SerializeField]
	private GameObject _bgSuperchest; //Field offset: 0xF8
	[SerializeField]
	private UIButton _buttonGet; //Field offset: 0x100
	[SerializeField]
	private GameObject _item; //Field offset: 0x108
	[SerializeField]
	private WidgetLayout _layout; //Field offset: 0x110
	[SerializeField]
	private WidgetLayout _chestDropLayout; //Field offset: 0x118
	[SerializeField]
	private UIScrollView _view; //Field offset: 0x120
	[SerializeField]
	private ScrollViewHelper _scrollViewHelper; //Field offset: 0x128
	[SerializeField]
	private float _progressAnimationTime; //Field offset: 0x130
	[SerializeField]
	private List<SlotLabelConfig> _slotLabelConfig; //Field offset: 0x138
	[SerializeField]
	private InventoryItemView _priceView; //Field offset: 0x140
	[SerializeField]
	private UILabel clanRankExpLabel; //Field offset: 0x148
	[SerializeField]
	private UILabel noEnoughSilverLabel; //Field offset: 0x150
	[SerializeField]
	private GameObject _superChestBuffGo; //Field offset: 0x158
	[SerializeField]
	private GameObject MultiOpen_Button; //Field offset: 0x160
	[SerializeField]
	private GameObject MultiOpen_CloseButton; //Field offset: 0x168
	[Header("SuperChest Label")]
	[SerializeField]
	private GameObject superChestLabel; //Field offset: 0x170
	[Header("Dynamic UI")]
	[SerializeField]
	private GameObject SingleChest; //Field offset: 0x178
	[SerializeField]
	private GameObject MultiplyChest; //Field offset: 0x180
	[Header("MutliBox UI")]
	[SerializeField]
	private UISlider SliderChests; //Field offset: 0x188
	[SerializeField]
	private UILabel SelectedBoxLabel; //Field offset: 0x190
	[SerializeField]
	private List<UITextureMasked> selectedChestsIcons; //Field offset: 0x198
	[SerializeField]
	private UIGrid gridIconsChests; //Field offset: 0x1A0
	[SerializeField]
	private Transform deactivateIconsRoot; //Field offset: 0x1A8
	[SerializeField]
	private GameObject sliderMultiplyChestBlocer; //Field offset: 0x1B0
	private string 丁丝丟丌万丆丕丂一; //Field offset: 0x1B8
	private string 丞丈丙专丆丆三丘且; //Field offset: 0x1C0
	internal bool 丛丕丛三丌一七一丌; //Field offset: 0x1C8
	internal bool 七东专丒丞万业丁业; //Field offset: 0x1C9
	private int 下丗世东丂与下丅专; //Field offset: 0x1CC
	private bool 且丕上三丟专丑上丕; //Field offset: 0x1D0
	private UIButton 世丛不丘丑一丘且东; //Field offset: 0x1D8
	private int 上上丅丘万丈丑业丞; //Field offset: 0x1E0
	private IDisposable 丛专业丁不万丝三丞; //Field offset: 0x1E8

	private bool 丙东丌丁丟丈丄不丏
	{
		private get { } //Length: 133
	}

	public ClanLootBoxInfoUI() { }

	protected virtual void OnDisable() { }

	protected virtual void OnEnable() { }

	public void RefreshSliderMultiBox() { }

	public void U_ChestBuy() { }

	public virtual void U_Hide() { }

	public void U_ShowMultiplyChestUI() { }

	private bool 丁丅东丘七丐且东丝() { }

	private void 丂万且业且丕一万业() { }

	private void 丈丐丌三一丅丛一东(int 丞丟丟上七丗不下丐) { }

	private void 丈丘一丞丂与一丞丙() { }

	private void 三七且丅丘丙丅且丞() { }

	protected virtual void 三丄丕丟丕三业丞丝() { }

	[IteratorStateMachine(typeof(丗丝丕三丙三专丝与))]
	private IEnumerator 上丗世丘丝七东与与(丂七丙丟丛东丄丑丑 丗下丕上丝丙丂不东) { }

	private List<丆东丛万七一丗与七> 下丅不丄不万丟丟不(List<丆东丛万七一丗与七> 丌丆东丒万丝业丛丘) { }

	private void 与上丁丂丏下丟一丅(string 丞东丙丄丑丈专丝丆) { }

	private List<丆东丛万七一丗与七> 丏丝丑不专丌丈业丗(bool 丑丒丟丁丗丄丆上且) { }

	private bool 丐丑丁丂丑业不丅丆(丆东丛万七一丗与七 世丅丐丆丘业丂丒丂) { }

	internal bool 丐丞丐丅丁丁丟丒丏(丆东丛万七一丗与七 世丅丐丆丘业丂丒丂) { }

	private void 且丅丌丒与丘东丛东(List<上丏丅东业丒三万丄> 丅不丙丐丅七世不丗) { }

	internal virtual void 丙一丈丞上万丑业丝(丌与丁丆丞丂下一丙 三丏丌丁上丟且丁丈, object 丗不专下丒丗丞丝丄 = null, 与丑不丙丞丅丒丒丐 三三三丛丒丂丙丟丒 = 0) { }

	private void 业丌丒丐丟丘丐丟丕() { }

	private string 业丞丙专丝丘丏七与(丟丌七丏丐上丆丒丘 东上业丞丂丕一丕丌, DivisionConfig 专丈不丝一专丐丈丑) { }

	private List<丆东丛万七一丗与七> 丝丑专且东丂丕且丑(丟丌七丏丐上丆丒丘 东上业丞丂丕一丕丌, bool 丑丒丟丁丗丄丆上且) { }

	private void 丝丙丘且丁丅丘东上() { }

	private bool 丞上业丘丁且七上专(丆东丛万七一丗与七 世丅丐丆丘业丂丒丂) { }

}
