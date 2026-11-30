//Type is in global namespace

internal sealed class SimpleProgressCellView : BaseProgressCellView
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Action <>9__31_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal void 与丗世七丙丙专丂丆() { }

	}

	[CompilerGenerated]
	private static Action<SimpleProgressCellView> 丌丄丐世丝丞东丘丛; //Field offset: 0x0
	[CompilerGenerated]
	private static Action<SimpleProgressCellView> 丘丏一丄世业丟丘丗; //Field offset: 0x8
	[SerializeField]
	private List<InventoryItemView> itemViews; //Field offset: 0x88
	[SerializeField]
	private List<InventoryItemView> priceView; //Field offset: 0x90
	[SerializeField]
	private List<ShowItemInfoScreenOnClick> itemInfoShower; //Field offset: 0x98
	[SerializeField]
	private ProgressCellSpinCurrencyCombiner currencyCounter; //Field offset: 0xA0
	[SerializeField]
	private List<GameObject> state_CanBuy; //Field offset: 0xA8
	[SerializeField]
	private List<GameObject> state_LockedNotEnough; //Field offset: 0xB0
	[SerializeField]
	private List<GameObject> state_LockedNeedPremium; //Field offset: 0xB8
	[SerializeField]
	private List<GameObject> state_LockedNeedPremiumAndCurrency; //Field offset: 0xC0
	[SerializeField]
	private List<GameObject> state_LockedEventCompleted; //Field offset: 0xC8
	[SerializeField]
	private List<GameObject> state_LockedByProgress; //Field offset: 0xD0
	[SerializeField]
	private List<GameObject> state_Obtained; //Field offset: 0xD8
	[SerializeField]
	private List<GameObject> enableIfCool; //Field offset: 0xE0
	[SerializeField]
	private List<GameObject> enableIfDefault; //Field offset: 0xE8
	[SerializeField]
	private List<GameObject> enableIfPremium; //Field offset: 0xF0
	[SerializeField]
	private AnimationRunner buyAnimationRunner; //Field offset: 0xF8
	private SimpleProgressView 丙丐丞丁下丞且上上; //Field offset: 0x100
	private 丑丈东专丙丑丈丑丙 丟丛世专丄丞丌专一; //Field offset: 0x108

	internal static event Action<SimpleProgressCellView> 丌丄丐世丝丞东丘丛
	{
		[CompilerGenerated]
		internal add { } //Length: 215
		[CompilerGenerated]
		internal remove { } //Length: 215
	}

	internal static event Action<SimpleProgressCellView> 丘丏一丄世业丟丘丗
	{
		[CompilerGenerated]
		internal add { } //Length: 223
		[CompilerGenerated]
		internal remove { } //Length: 223
	}

	internal 丑丈东专丙丑丈丑丙 万丂丞七丙一丆丆丛
	{
		internal get { } //Length: 8
	}

	internal SimpleProgressView 万世丘丐上三业丌丘
	{
		internal get { } //Length: 8
	}

	public SimpleProgressCellView() { }

	protected virtual void OnDisable() { }

	protected virtual void OnEnable() { }

	public void U_Buy() { }

	public void U_BuyWithoutRewardWindow() { }

	internal 丑丈东专丙丑丈丑丙 丅丕丈丘丘丏丕世丛() { }

	internal virtual void 三丄丕丟丕三业丞丝() { }

	[CompilerGenerated]
	internal static void 上且丂丟不丈丈丄一(Action<SimpleProgressCellView> 丞丟丟上七丗不下丐) { }

	[CompilerGenerated]
	internal static void 丒丙丛丂丝下丄一一(Action<SimpleProgressCellView> 丞丟丟上七丗不下丐) { }

	private void 且丝丅不丂丅一丂上(bool 丐丒世东丗丏丝丄万 = false) { }

	internal virtual void 丙一丈丞上万丑业丝(七世丒丂不万上丅东 丐下丝丁丁丏丆万丁, BaseProgressView 且丘专下丄丝丌丒丝) { }

	internal SimpleProgressView 丙丛丘丞丙丞丞丘一() { }

	[CompilerGenerated]
	private void 丛丆丞业丈下业与不(InventoryItemView 丈丞丗丞丞丂世丆丒) { }

	[CompilerGenerated]
	internal static void 东一丄一丏丝丛丅丈(Action<SimpleProgressCellView> 丞丟丟上七丗不下丐) { }

	[CompilerGenerated]
	private void 丝专丅丘万万丈丙丂(InventoryItemView 丈丞丗丞丞丂世丆丒) { }

	[CompilerGenerated]
	internal static void 丞七丟丁丛丏业丐不(Action<SimpleProgressCellView> 丞丟丟上七丗不下丐) { }

}
