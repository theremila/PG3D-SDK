//Type is in global namespace

internal sealed class AccumulativeProgressCellView : BaseProgressCellView
{
	[CompilerGenerated]
	private sealed class 下丁丏丐丝丟丌丄一
	{
		public bool showCounter; //Field offset: 0x10

		public 下丁丏丐丝丟丌丄一() { }

		internal void 丒丘丒业丌世丄万丏(UILabel label) { }

	}

	[CompilerGenerated]
	private static Action<AccumulativeProgressCellView> 世丗一丝丕丘丈不丗; //Field offset: 0x0
	private const string 丛万专业丏丅丈丆丕; //Field offset: 0x0
	[CompilerGenerated]
	private static Action<AccumulativeProgressCellView> 三东丘业七一丞世丙; //Field offset: 0x8
	[SerializeField]
	protected List<InventoryItemView> itemViews; //Field offset: 0x88
	[SerializeField]
	private List<UILabel> cellId; //Field offset: 0x90
	[SerializeField]
	private SimpleProgressBarWithAnimation progressBar; //Field offset: 0x98
	[SerializeField]
	internal BarFillPoint barFillPoint; //Field offset: 0xA0
	[SerializeField]
	private List<InventoryItemView> needExp; //Field offset: 0xA8
	[SerializeField]
	private InventoryItemView currentExp; //Field offset: 0xB0
	[SerializeField]
	private InventoryItemView expItemView; //Field offset: 0xB8
	[SerializeField]
	private List<UILabel> currentAndMaxExpOfCell; //Field offset: 0xC0
	[SerializeField]
	private bool clampCurrentExpByMax; //Field offset: 0xC8
	[SerializeField]
	private UILabel rarity; //Field offset: 0xD0
	[SerializeField]
	private List<UIRect> rectsToUpdate; //Field offset: 0xD8
	[SerializeField]
	private int barSizeNormal; //Field offset: 0xE0
	[SerializeField]
	private int barSizeShort; //Field offset: 0xE4
	[SerializeField]
	private int barSizeZero; //Field offset: 0xE8
	[SerializeField]
	private List<GameObject> enableIfCanGiveReward; //Field offset: 0xF0
	[SerializeField]
	private List<GameObject> enableIfRewarded; //Field offset: 0xF8
	[SerializeField]
	private List<GameObject> enableIfLockedOnlyByExp; //Field offset: 0x100
	[SerializeField]
	private List<GameObject> enableIfLockedOnlyByPremium; //Field offset: 0x108
	[SerializeField]
	private List<GameObject> enableIfLockedByPremiumAndExp; //Field offset: 0x110
	[SerializeField]
	private List<GameObject> enableIfLockedByProgress; //Field offset: 0x118
	[SerializeField]
	private List<GameObject> enableIfDefault; //Field offset: 0x120
	[SerializeField]
	private List<GameObject> enableIfCool; //Field offset: 0x128
	[SerializeField]
	private List<GameObject> enableIfPremium; //Field offset: 0x130
	[SerializeField]
	private List<GameObject> enableIfFirst; //Field offset: 0x138
	[SerializeField]
	private List<GameObject> enableIfLast; //Field offset: 0x140
	[SerializeField]
	private List<GameObject> disableIfFirst; //Field offset: 0x148
	[SerializeField]
	private List<GameObject> disableIfLast; //Field offset: 0x150
	[SerializeField]
	private List<GameObject> enableIfAllCollected; //Field offset: 0x158
	[SerializeField]
	private List<GameObject> disableIfAllCollected; //Field offset: 0x160
	[SerializeField]
	private List<GameObject> enableIfCompleted; //Field offset: 0x168
	[SerializeField]
	private List<GameObject> disableIfCompleted; //Field offset: 0x170
	[SerializeField]
	private List<UILabel> expAmount; //Field offset: 0x178
	[SerializeField]
	private UILabel premiumExpAmount; //Field offset: 0x180
	[SerializeField]
	private SimpleBunner getBanner; //Field offset: 0x188
	[SerializeField]
	private SimpleBunner getBannerPremium; //Field offset: 0x190
	[SerializeField]
	private List<UILabel> tailNumberLabels; //Field offset: 0x198
	[SerializeField]
	private List<GameObject> enableIfTailRepeat; //Field offset: 0x1A0
	private UILabel[] 与丄专丝丑丝丒丐丄; //Field offset: 0x1A8
	private string 七丑丆七世丙丛不丗; //Field offset: 0x1B0
	internal float 万一不上丆丂丂丂丒; //Field offset: 0x1B8
	private int 上业丆三下丙专丈丁; //Field offset: 0x1BC
	private int 丒丅专丞丌丄下上专; //Field offset: 0x1C0
	private 丂七丙丟丛东丄丑丑 丛丛丐不丁下丏业下; //Field offset: 0x1C8
	private int 丌上下丞业七丞上丐; //Field offset: 0x208
	private AccumulativeProgressView 东丗不丏丟一丅三世; //Field offset: 0x210
	private 丒丅专丘丄万丙三与 与万丗丟丝业专一不; //Field offset: 0x218

	internal static event Action<AccumulativeProgressCellView> 三东丘业七一丞世丙
	{
		[CompilerGenerated]
		internal add { } //Length: 223
		[CompilerGenerated]
		internal remove { } //Length: 223
	}

	internal static event Action<AccumulativeProgressCellView> 世丗一丝丕丘丈不丗
	{
		[CompilerGenerated]
		internal add { } //Length: 215
		[CompilerGenerated]
		internal remove { } //Length: 215
	}

	internal AccumulativeProgressView 丅丁丆下万下丈丛丁
	{
		internal get { } //Length: 8
	}

	internal 丒丅专丘丄万丙三与 丈上上丗不丝丟丙丅
	{
		internal get { } //Length: 8
	}

	private bool 丌丂与丁业专万丞丏
	{
		private get { } //Length: 82
	}

	private bool 丑上丁丛七丕丈专丅
	{
		private get { } //Length: 131
	}

	private bool 丙下一丑丐业专丘丒
	{
		private get { } //Length: 213
	}

	public AccumulativeProgressCellView() { }

	protected virtual void OnDisable() { }

	protected virtual void OnEnable() { }

	public void U_ButtonPressed() { }

	public void U_ShowItemInfo() { }

	private void Update() { }

	[CompilerGenerated]
	internal static void 丁一丁东丈丑丘丒三(Action<AccumulativeProgressCellView> 丞丟丟上七丗不下丐) { }

	[CompilerGenerated]
	internal static void 丄丙专东丞东丙万不(Action<AccumulativeProgressCellView> 丞丟丟上七丗不下丐) { }

	internal void 丅丄丏丙丄下丑丙与(int 东丆丂丄丟丟上丁丁, int 东世下丟七下丟业丏, bool 丛丌丏七丙世丑丒丑) { }

	private bool 丅丈丏与七上丂丞不() { }

	[CompilerGenerated]
	private void 丅业丗且丈业下世且(InventoryItemView 丈丞丗丞丞丂世丆丒) { }

	private void 丅丟丝丘丄丗不丞丟(七世丒丂不万上丅东 丐下丝丁丁丏丆万丁, 丏丄上丑丆丏丝丘业 上东丄世丂丁七丈丝) { }

	internal bool 万丈专万丏丂三丈业() { }

	internal virtual void 三丄丕丟丕三业丞丝() { }

	[CompilerGenerated]
	internal static void 三东丆丆一丟丅丛与(Action<AccumulativeProgressCellView> 丞丟丟上七丗不下丐) { }

	internal AccumulativeProgressView 丌丐一丕丗丘丞丈丞() { }

	internal bool 与丈丈七下不七下丟() { }

	[CompilerGenerated]
	internal static void 与下丅东丘丛一丅丏(Action<AccumulativeProgressCellView> 丞丟丟上七丗不下丐) { }

	private bool 丏丛丕一业下丂丁丌() { }

	private bool 丑丅业万且丟东丗七() { }

	private bool 专且丏丏丞丏专上丗() { }

	internal int 世业一丞下丅下丝丝() { }

	internal virtual void 丙一丈丞上万丑业丝(七世丒丂不万上丅东 丐下丝丁丁丏丆万丁, BaseProgressView 且丘专下丄丝丌丒丝) { }

	private bool 丙下丆世丈丞丟七丞() { }

	private void 丙专三丂万丁下丏与() { }

	private int 业一丑七专丘东丁丁() { }

	private bool 丝丈丘且丟丂丒丂七() { }

	private void 丟一丂丌下丑专丂业() { }

	internal 丒丅专丘丄万丙三与 丟世丐与七万丑下丑() { }

}
