namespace PGCompany;

internal class InventoryItemView : MonoBehaviour, 丕世丆丐万丆三业丒<丟七世丄一世一丘上>
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Action<UISprite> <>9__128_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal void 丂丁上专丆丆东东三(UISprite x) { }

	}

	[CompilerGenerated]
	private sealed class 丁三七万丘丂丌下七
	{
		public 七丆丅东丟丅丛丈丒 lootBoxItem; //Field offset: 0x10

		public 丁三七万丘丂丌下七() { }

		internal void 世业下丄丐丙丝丗丗(UILabel x) { }

	}

	[CompilerGenerated]
	private sealed class 丂丟丛与丅丅一且丝
	{
		public 丞丙丄不东丘下丕丆 module; //Field offset: 0x10

		public 丂丟丛与丅丅一且丝() { }

		internal bool 丙丆丒丈丌不丝丗下(丟七世丄一世一丘上 x) { }

	}

	[CompilerGenerated]
	private sealed class 丐丑丛业丑且丐七丟
	{
		public string textCount; //Field offset: 0x10

		public 丐丑丛业丑且丐七丟() { }

		internal void 丂万丟丕丐东丝丘丘(UILabel x) { }

		internal void 上丒与丐丆下丄东一(UILabel x) { }

	}

	[CompilerGenerated]
	private sealed class 丑丈丄丐丒丕丙且丒
	{
		public InventoryItemView <>4__this; //Field offset: 0x10
		public UIBasicSprite target; //Field offset: 0x18
		public 丟七世丄一世一丘上 context; //Field offset: 0x20

		public 丑丈丄丐丒丕丙且丒() { }

		internal void 丌丐且下丛丏且一丛(Texture texture) { }

	}

	[CompilerGenerated]
	private sealed class 丑丏专丁丛丈丕一万
	{
		public string textCount; //Field offset: 0x10

		public 丑丏专丁丛丈丕一万() { }

		internal void 丁丁丛丑三七七丞业(UILabel x) { }

	}

	[CompilerGenerated]
	private sealed class 丕不下世上丆七丗丆
	{
		public string text; //Field offset: 0x10

		public 丕不下世上丆七丗丆() { }

		internal void 丄丐丟丙丂丁丁下丈(UILabel x) { }

	}

	[CompilerGenerated]
	private sealed class 世丙七专丙丗丗丙丆
	{
		public OfferItem offerItem; //Field offset: 0x10

		public 世丙七专丙丗丗丙丆() { }

		internal void 丁专七上丛不上丌万(UILabel x) { }

	}

	[CompilerGenerated]
	private sealed class 丙一丟丄丕万丒且万
	{
		public 丞丙丄不东丘下丕丆 inventoryItem; //Field offset: 0x10
		public InventoryItemView <>4__this; //Field offset: 0x18

		public 丙一丟丄丕万丒且万() { }

		internal void 丒一一业丛三丑丆东(UILabel x) { }

	}

	[CompilerGenerated]
	private sealed class 业丈丒丏且丅与与东
	{
		public string name; //Field offset: 0x10

		public 业丈丒丏且丅与与东() { }

		internal void 与丗且丆东丈丏下三(UILabel x) { }

	}

	[CompilerGenerated]
	private static Action<InventoryItemView> 东东丙东一丛世丗丝; //Field offset: 0x0
	[CompilerGenerated]
	private Action<InventoryItemView> 下与丗专与丏丂不下; //Field offset: 0x20
	[Header("common")]
	public UIWidget Widget; //Field offset: 0x28
	[SerializeField]
	private GameObject commonContainer; //Field offset: 0x30
	[SerializeField]
	private BaseArmoryCell _armoryCell; //Field offset: 0x38
	[SerializeField]
	private UIBasicSprite _texture; //Field offset: 0x40
	[SerializeField]
	private UIBasicSprite _icon; //Field offset: 0x48
	[SerializeField]
	private List<UILabel> _nameLabels; //Field offset: 0x50
	[SerializeField]
	private bool _showCategoryForModules; //Field offset: 0x58
	[SerializeField]
	private List<UILabel> _descriptionLabels; //Field offset: 0x60
	[SerializeField]
	private GameObject _countContainer; //Field offset: 0x68
	[SerializeField]
	private List<UILabel> _itemCountLabels; //Field offset: 0x70
	[SerializeField]
	private UILabel _itemTypeAndRarityLabel; //Field offset: 0x78
	[SerializeField]
	private GameObject _countSingleContainer; //Field offset: 0x80
	[SerializeField]
	private List<UILabel> _itemCountSingleLabels; //Field offset: 0x88
	[SerializeField]
	private UILabel _itemSecondsLabel; //Field offset: 0x90
	[SerializeField]
	private TimerUI _itemTimeUI; //Field offset: 0x98
	[SerializeField]
	private List<GameObject> _purchasedGO; //Field offset: 0xA0
	[SerializeField]
	private List<GameObject> _notPurchasedGO; //Field offset: 0xA8
	[SerializeField]
	private InventoryItemInfoView _itemInfoView; //Field offset: 0xB0
	[SerializeField]
	private InventoryItemInfoViewArsenal _itemInfoViewArsenal; //Field offset: 0xB8
	[SerializeField]
	private WidgetLayout _upStarsContainer; //Field offset: 0xC0
	[SerializeField]
	private UISprite _upStar; //Field offset: 0xC8
	[Header("Rarity")]
	[SerializeField]
	private List<UIWidget> rarityColor; //Field offset: 0xD0
	[SerializeField]
	private List<RarityColorEntry> newRarityColorEntries; //Field offset: 0xD8
	[SerializeField]
	private GameObject _unCommonRarityContainer; //Field offset: 0xE0
	[SerializeField]
	private GameObject _commonRarityContainer; //Field offset: 0xE8
	[SerializeField]
	private GameObject _rareRarityContainer; //Field offset: 0xF0
	[SerializeField]
	private GameObject _epicRarityContainer; //Field offset: 0xF8
	[SerializeField]
	private GameObject _legendaryRarityContainer; //Field offset: 0x100
	[SerializeField]
	private GameObject _mythicRarityContainer; //Field offset: 0x108
	[Header("module")]
	[SerializeField]
	private GameObject moduleContainer; //Field offset: 0x110
	[SerializeField]
	private UILabel countLabel; //Field offset: 0x118
	[SerializeField]
	private GameObject canUpgrade; //Field offset: 0x120
	[SerializeField]
	private UILabel levelLabel; //Field offset: 0x128
	[SerializeField]
	private UISprite typeSprite; //Field offset: 0x130
	[SerializeField]
	private UISprite propertySprite; //Field offset: 0x138
	[SerializeField]
	private UISprite categorySprite; //Field offset: 0x140
	[SerializeField]
	private UIBasicSprite categorySpriteBG; //Field offset: 0x148
	[SerializeField]
	private GameObject newLabel; //Field offset: 0x150
	[Header("moduleChest")]
	[SerializeField]
	private GameObject moduleChestContainer; //Field offset: 0x158
	[SerializeField]
	private UILabel timerLabel; //Field offset: 0x160
	[SerializeField]
	private UILabel maxTimeLabel; //Field offset: 0x168
	[SerializeField]
	private UILabel modulesCountLabel; //Field offset: 0x170
	[SerializeField]
	private GameObject dafaultState; //Field offset: 0x178
	[SerializeField]
	private GameObject openingState; //Field offset: 0x180
	[SerializeField]
	private GameObject opendState; //Field offset: 0x188
	[SerializeField]
	private GameObject noTimeState; //Field offset: 0x190
	[Header("weapon")]
	[SerializeField]
	private GameObject _weaponContainer; //Field offset: 0x198
	[SerializeField]
	private UILabel _weaponLevel; //Field offset: 0x1A0
	[SerializeField]
	private UIWidget _weaponLevelBG; //Field offset: 0x1A8
	[Header("gadget")]
	[SerializeField]
	private GameObject _gadgetContainer; //Field offset: 0x1B0
	[Header("division")]
	[SerializeField]
	private GameObject _divisionContainer; //Field offset: 0x1B8
	[SerializeField]
	private UISprite _divisionSprite; //Field offset: 0x1C0
	[SerializeField]
	private bool _useMiniIcon; //Field offset: 0x1C8
	[Header("CommonSettings")]
	[SerializeField]
	private GameObject enableIfParts; //Field offset: 0x1D0
	[SerializeField]
	private GameObject bisableIfParts; //Field offset: 0x1D8
	[SerializeField]
	private WidgetLayout widgetLayout; //Field offset: 0x1E0
	[SerializeField]
	private ItemCountView itemCountView; //Field offset: 0x1E8
	[SerializeField]
	private ItemCraftBarView itemCraftBarView; //Field offset: 0x1F0
	[SerializeField]
	private ItemMeshView itemMeshView; //Field offset: 0x1F8
	[SerializeField]
	private ItemCoolnessView itemCoolnessView; //Field offset: 0x200
	[SerializeField]
	internal RewardParticlesSource rewardParticlesSource; //Field offset: 0x208
	private List<ItemViewComponent> 丐丅丗丌丂丏东上专; //Field offset: 0x210
	[SerializeField]
	internal SimpleTweenePlayer simpleTweenePlayer; //Field offset: 0x218
	[Header("pet")]
	[SerializeField]
	private UIBasicSprite _petBackgorund; //Field offset: 0x220
	[SerializeField]
	private UIBasicSprite _petIcon; //Field offset: 0x228
	[Header("weapon skin")]
	[SerializeField]
	private GameObject _weaponForSkinContainer; //Field offset: 0x230
	[SerializeField]
	private UILabel _weaponForSkinNameLabel; //Field offset: 0x238
	[Header("OneLabelPrice")]
	[SerializeField]
	private UILabel _oneLabelPrice; //Field offset: 0x240
	[SerializeField]
	private string _oneLabelPriceText; //Field offset: 0x248
	[CompilerGenerated]
	private 丟七世丄一世一丘上 <三丛上万丗丆专与七>k__BackingField; //Field offset: 0x250
	[CompilerGenerated]
	private 上丕丂业丈丐七丆上 <七与万丛业丑专丛丞>k__BackingField; //Field offset: 0x258
	[CompilerGenerated]
	private int <丐不丘丅丙丕丁丑三>k__BackingField; //Field offset: 0x298
	[CompilerGenerated]
	private ItemRarity <下丑东东丁丞丛丙丞>k__BackingField; //Field offset: 0x29C
	[CompilerGenerated]
	private bool <三丈与丟丒不丈丏专>k__BackingField; //Field offset: 0x2A0
	private List<UISprite> 专丞丑丁丁丅不万且; //Field offset: 0x2A8

	internal event Action<InventoryItemView> 下与丗专与丏丂不下
	{
		[CompilerGenerated]
		internal add { } //Length: 172
		[CompilerGenerated]
		internal remove { } //Length: 172
	}

	internal static event Action<InventoryItemView> 东东丙东一丛世丗丝
	{
		[CompilerGenerated]
		internal add { } //Length: 215
		[CompilerGenerated]
		internal remove { } //Length: 215
	}

	internal WidgetLayout 七丛世上丞丐丌上不
	{
		internal get { } //Length: 8
	}

	internal int 丄与丕东丝且上丞不
	{
		[CompilerGenerated]
		internal get { } //Length: 7
		[CompilerGenerated]
		private set { } //Length: 7
	}

	internal bool 万七丝丄万丙七丗丗
	{
		[CompilerGenerated]
		internal get { } //Length: 8
		[CompilerGenerated]
		internal set { } //Length: 7
	}

	public private 上丕丂业丈丐七丆上 上丕丂业丈丐七丆上
	{
		[CompilerGenerated]
		 get { } //Length: 47
		[CompilerGenerated]
		private set { } //Length: 57
	}

	internal bool 下丁七丕世丈与丗丝
	{
		internal get { } //Length: 8
	}

	internal UIBasicSprite 丌丕丅丄且丙下且一
	{
		internal get { } //Length: 5
	}

	internal UIBasicSprite 丒且丏丑七丂丒丗丐
	{
		internal get { } //Length: 5
	}

	internal ItemRarity 东一且不丕丝丄丌专
	{
		[CompilerGenerated]
		internal get { } //Length: 7
		[CompilerGenerated]
		private set { } //Length: 7
	}

	public private override 丟七世丄一世一丘上 东三丕东丟万世专丆
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public List<UILabel> 丞与七三七上东与丁
	{
		 get { } //Length: 5
	}

	public InventoryItemView() { }

	[CompilerGenerated]
	public override 丟七世丄一世一丘上 get_Context() { }

	[CompilerGenerated]
	public 上丕丂业丈丐七丆上 get_ItemParams() { }

	public List<UILabel> get_NameLabels() { }

	private void OnDestroy() { }

	private void OnDisable() { }

	private void OnEnable() { }

	public void Setup(OfferItem 丏丅丙丐丐丗业上丐) { }

	public override void Setup(丟七世丄一世一丘上 丁丝七丟丅丑丁丛丌) { }

	public void Setup(不丟丄三丞丑丛丏丘 三丕丝丈丞丟丞丂与) { }

	public void Setup(丁东七丁七丘丌三丛 丁丝七丟丅丑丁丛丌) { }

	public void Setup(上丕丂业丈丐七丆上 丗下一东丒丟丙七东) { }

	public void Setup(丟七世丄一世一丘上 万丙且丕丑丛丕下下, 上丕丂业丈丐七丆上 丗下一东丒丟丙七东) { }

	public void U_ShowItemInfo() { }

	[CompilerGenerated]
	internal int 一上丕丙丏丅七世丟() { }

	private void 一专丟丝上世专业万(丂丕丌丞丏一专丂上 丛世万世丅不丝三上) { }

	[CompilerGenerated]
	private void 丁丘丈丝丐丗下七丕(丟七世丄一世一丘上 丞丟丙丅下万丒丙七) { }

	private void 丁丞丅丞丗与丙丟丆(ItemRarity 下丐丆且丆与丝丁上) { }

	private void 丂三且不业丝一丗且(上丕丂业丈丐七丆上 丗下一东丒丟丙七东) { }

	private string 丂丐丒专专丛不东丐(bool 丁世丙业丁丛与世丅) { }

	private void 丂丝丕丐丐万丙丘丝(上丕丂业丈丐七丆上 丗下一东丒丟丙七东) { }

	internal bool 七万丂丁万上丘丙下() { }

	[CompilerGenerated]
	internal bool 七专丂三与丗丝丄与() { }

	private void 丄上丘世丑不与丐丝() { }

	internal static Texture 丄丟丅东丈世万丑丌(ItemRarity 丒且与丛丝丈一丐丛) { }

	[CompilerGenerated]
	private void 丅上丝一丝丛丁不不(UILabel 丛丟丆丅丆丞丟丗丁) { }

	[CompilerGenerated]
	internal void 丅东丏七丈丘世丙丐(Action<InventoryItemView> 丞丟丙丅下万丒丙七) { }

	[CompilerGenerated]
	internal static void 丆丌上丞丑万丄专丐(Action<InventoryItemView> 丞丟丙丅下万丒丙七) { }

	private bool 三七丕且丐丞东丅丟(丟七世丄一世一丘上 一丒不万丕丟丞丆丆) { }

	[CompilerGenerated]
	internal void 下且三丝丗业万东丒(bool 丞丟丙丅下万丒丙七) { }

	private void 丌丕专丈一一业丆丕() { }

	[CompilerGenerated]
	internal ItemRarity 不三与且丌专丕丐业() { }

	internal WidgetLayout 不丝丅丗一丆不上上() { }

	private void 与丄万丌三三不三丐(int 下丛下丗世丘丆三丗, int 专七丆丟丌丅业业且) { }

	private void 与专丒丌丛下一上丁(int 丗丟世下不不丂丄丁, int 世丂东上一三丈与不) { }

	private void 丏世丟丐七丌世丏万(与丟专丟丑丘丂上丆 丗丏丏丛丈丞东丅万) { }

	internal UIBasicSprite 丑丁丒专且丐丐三专() { }

	private void 丑世且丘丒丅丐下丄(int 丝三丘丂丛丙专丛丏) { }

	[CompilerGenerated]
	private void 专丆丒上丕且万丄上(UILabel 丛丟丆丅丆丞丟丗丁) { }

	private void 丗丙丗且丑与丌东丞() { }

	internal void 丗业且丐上丆与丟丏(ItemRarity 下丐丆且丆与丝丁上) { }

	[CompilerGenerated]
	private void 且上专三丛丌丗丙丄(上丕丂业丈丐七丆上 丞丟丙丅下万丒丙七) { }

	private void 且丗世丏丗丘业丞丝() { }

	private void 且丛丏专七东丙丄一() { }

	private void 且丟世世世丙三世丞(上丕丂业丈丐七丆上 丗下一东丒丟丙七东) { }

	[CompilerGenerated]
	internal static void 丕与三丁七丕丅丄且(Action<InventoryItemView> 丞丟丙丅下万丒丙七) { }

	private void 世丟丒一上丛丁丐丐(七丌丆一丒上一丏丕 丞丆东丆与丐丅丑丈) { }

	private Texture 丙丑丐丟丆专丝不丛(丟七世丄一世一丘上 丁丝七丟丅丑丁丛丌) { }

	private void 丙丒丙丗丘不丑且丏() { }

	private void 丛七丏丁丒丝丗丒丆() { }

	internal UIBasicSprite 东三且上丕丞丅东丅() { }

	[CompilerGenerated]
	private void 东丐业业三丕不丁丐(ItemRarity 丞丟丙丅下万丒丙七) { }

	[CompilerGenerated]
	internal void 丞且丅下一且丌万不(Action<InventoryItemView> 丞丟丙丅下万丒丙七) { }

	[CompilerGenerated]
	private void 丟丅丞业上业丌且三(int 丞丟丙丅下万丒丙七) { }

}
