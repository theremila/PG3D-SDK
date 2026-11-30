namespace PGCompany;

internal class InventoryItemView : MonoBehaviour, 丞业丐不丙丙丒丏东<丆东丛万七一丗与七>
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Action<UISprite> <>9__128_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal void 丌世丏丕七丏丌不丒(UISprite x) { }

	}

	[CompilerGenerated]
	private sealed class 丂丘上丙丑且下丆一
	{
		public 且丑一丄丄丁丌丆丕 module; //Field offset: 0x10

		public 丂丘上丙丑且下丆一() { }

		internal bool 丌专专不三上丐三与(丆东丛万七一丗与七 x) { }

	}

	[CompilerGenerated]
	private sealed class 上丅专丗且业下丄丑
	{
		public string text; //Field offset: 0x10

		public 上丅专丗且业下丄丑() { }

		internal void 丐东丆业且东上丞丞(UILabel x) { }

	}

	[CompilerGenerated]
	private sealed class 下世万丌一丈丒丗丒
	{
		public OfferItem offerItem; //Field offset: 0x10

		public 下世万丌一丈丒丗丒() { }

		internal void 世丐丘一七一丌丛丟(UILabel x) { }

	}

	[CompilerGenerated]
	private sealed class 丗丄丞丙七一丞丂丝
	{
		public string textCount; //Field offset: 0x10

		public 丗丄丞丙七一丞丂丝() { }

		internal void 三东丛丕丟且七万丈(UILabel x) { }

		internal void 丟丗丂丁丛丝丟丌东(UILabel x) { }

	}

	[CompilerGenerated]
	private sealed class 世丁丌丝丂七丒丐下
	{
		public string textCount; //Field offset: 0x10

		public 世丁丌丝丂七丒丐下() { }

		internal void 丙下一专丈上丕丕下(UILabel x) { }

	}

	[CompilerGenerated]
	private sealed class 世丝七七丝世丛东一
	{
		public 丁丏丙丑万丌丑三七 lootBoxItem; //Field offset: 0x10

		public 世丝七七丝世丛东一() { }

		internal void 七丝世万丙丒丗上丞(UILabel x) { }

	}

	[CompilerGenerated]
	private sealed class 丘万丅上下丙一专世
	{
		public 且丑一丄丄丁丌丆丕 inventoryItem; //Field offset: 0x10
		public InventoryItemView <>4__this; //Field offset: 0x18

		public 丘万丅上下丙一专世() { }

		internal void 一一与专丑丞专丞下(UILabel x) { }

	}

	[CompilerGenerated]
	private sealed class 丘丐丟丄丆万丑丈丅
	{
		public InventoryItemView <>4__this; //Field offset: 0x10
		public UIBasicSprite target; //Field offset: 0x18
		public 丆东丛万七一丗与七 context; //Field offset: 0x20

		public 丘丐丟丄丆万丑丈丅() { }

		internal void 东丄万丘丐丄丌丑丙(Texture texture) { }

	}

	[CompilerGenerated]
	private sealed class 丙专丕东丐丝世丑丅
	{
		public string name; //Field offset: 0x10

		public 丙专丕东丐丝世丑丅() { }

		internal void 一丂丐丝业丛业丄丁(UILabel x) { }

	}

	[CompilerGenerated]
	private static Action<InventoryItemView> 丕世丐丁丟丛东丙不; //Field offset: 0x0
	[CompilerGenerated]
	private Action<InventoryItemView> 丐丏丞丟丐丆丁世丙; //Field offset: 0x20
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
	private List<ItemViewComponent> 不丄丞丁一丆丂不丌; //Field offset: 0x210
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
	private 丆东丛万七一丗与七 <与丌丄专东业上丐丑>k__BackingField; //Field offset: 0x250
	[CompilerGenerated]
	private 丂七丙丟丛东丄丑丑 <丆世专丞不丗上丞万>k__BackingField; //Field offset: 0x258
	[CompilerGenerated]
	private int <丙且万丕丘丐丆上丛>k__BackingField; //Field offset: 0x298
	[CompilerGenerated]
	private ItemRarity <丂丟丞七万业丟丛丁>k__BackingField; //Field offset: 0x29C
	[CompilerGenerated]
	private bool <丗不丟世丐丅与丆丆>k__BackingField; //Field offset: 0x2A0
	private List<UISprite> 丙下三丐丁丘丂丆丆; //Field offset: 0x2A8

	internal event Action<InventoryItemView> 丐丏丞丟丐丆丁世丙
	{
		[CompilerGenerated]
		internal add { } //Length: 172
		[CompilerGenerated]
		internal remove { } //Length: 172
	}

	internal static event Action<InventoryItemView> 丕世丐丁丟丛东丙不
	{
		[CompilerGenerated]
		internal add { } //Length: 215
		[CompilerGenerated]
		internal remove { } //Length: 215
	}

	public private 丂七丙丟丛东丄丑丑 丂七丙丟丛东丄丑丑
	{
		[CompilerGenerated]
		 get { } //Length: 47
		[CompilerGenerated]
		private set { } //Length: 57
	}

	internal UIBasicSprite 丆下丐丗不丑丂丆丆
	{
		internal get { } //Length: 5
	}

	internal int 丌丕丌丗下万上万业
	{
		[CompilerGenerated]
		internal get { } //Length: 7
		[CompilerGenerated]
		private set { } //Length: 7
	}

	public List<UILabel> 不一丗万丟万丐下业
	{
		 get { } //Length: 5
	}

	public private override 丆东丛万七一丗与七 与丐七与下丞丘丘丐
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	internal WidgetLayout 丕三丘东不丝丌丞丐
	{
		internal get { } //Length: 8
	}

	internal UIBasicSprite 世丟东丗三丐丄三丛
	{
		internal get { } //Length: 5
	}

	internal bool 丘与业与丌丁丛丟东
	{
		internal get { } //Length: 8
	}

	internal ItemRarity 东丂丄丗下丞丄下丗
	{
		[CompilerGenerated]
		internal get { } //Length: 7
		[CompilerGenerated]
		private set { } //Length: 7
	}

	internal bool 丟丘下业不一业世万
	{
		[CompilerGenerated]
		internal get { } //Length: 8
		[CompilerGenerated]
		internal set { } //Length: 7
	}

	public InventoryItemView() { }

	[CompilerGenerated]
	public override 丆东丛万七一丗与七 get_Context() { }

	[CompilerGenerated]
	public 丂七丙丟丛东丄丑丑 get_ItemParams() { }

	public List<UILabel> get_NameLabels() { }

	private void OnDestroy() { }

	private void OnDisable() { }

	private void OnEnable() { }

	public void Setup(OfferItem 七丙丑且三业丙业丁) { }

	public void Setup(丌专丅下丅丄业丞丄 丁与丆丞且丄七下与) { }

	public void Setup(丂七丙丟丛东丄丑丑 丗丞丟业丑丗上丞丛) { }

	public void Setup(丆东丛万七一丗与七 世丅丐丆丘业丂丒丂, 丂七丙丟丛东丄丑丑 丗丞丟业丑丗上丞丛) { }

	public void Setup(丁丁专丙丐东与丛丅 丌世丏一世丁不丏丐) { }

	public override void Setup(丆东丛万七一丗与七 丁与丆丞且丄七下与) { }

	public void U_ShowItemInfo() { }

	private void 一万七一丑三丂丏与() { }

	internal void 一下丑丈与下丂丛东(ItemRarity 丟不世丕丗七丟丘丕) { }

	private void 一丒丐丟丟丆丅丑下(ItemRarity 丟不世丕丗七丟丘丕) { }

	[CompilerGenerated]
	internal void 一丒丟丛丞丈丛一丅(Action<InventoryItemView> 丞丟丟上七丗不下丐) { }

	[CompilerGenerated]
	private void 丁上不业丑上丗丆万(int 丞丟丟上七丗不下丐) { }

	[CompilerGenerated]
	private void 丁丐七丂丄丌与不丒(丆东丛万七一丗与七 丞丟丟上七丗不下丐) { }

	[CompilerGenerated]
	internal static void 七三丑丌上丘丈丆丐(Action<InventoryItemView> 丞丟丟上七丗不下丐) { }

	internal UIBasicSprite 丄丆丕下丆丌业丝丏() { }

	[CompilerGenerated]
	internal int 丄丘专东一丝丞丙丞() { }

	private void 丅三丝世万一东与丄(int 且丌丑丟丟一世不丙, int 万丅三且丏丗丘业与) { }

	private void 丅丒丞丌万万业丏丝() { }

	[CompilerGenerated]
	internal ItemRarity 丆丕丞且专丈上丂丞() { }

	[CompilerGenerated]
	private void 三丏七丝一丁丕丈与(UILabel 丈丞丗丞丞丂世丆丒) { }

	internal UIBasicSprite 上丁丝三丗且三下上() { }

	private void 丌丆丙三丞上丈丅丄(丕丙丏丏下丘不丝丆 且丂丆上丞丒万丂丂) { }

	private void 丌与丆丝丑丛专一丒(丂七丙丟丛东丄丑丑 丗丞丟业丑丗上丞丛) { }

	[CompilerGenerated]
	internal void 不一丙丏万丑丞丆丟(bool 丞丟丟上七丗不下丐) { }

	private Texture 不丁丙三专一丁丟丐(丆东丛万七一丗与七 丁与丆丞且丄七下与) { }

	[CompilerGenerated]
	private void 不丘丒丞丄丐一丝丐(丂七丙丟丛东丄丑丑 丞丟丟上七丗不下丐) { }

	internal WidgetLayout 丏丗丞丝丂丁丞丘三() { }

	[CompilerGenerated]
	private void 丐世丂丛一丑丄丝上(UILabel 丈丞丗丞丞丂世丆丒) { }

	private void 丒丅丁丟丄丂丛业丅(int 不丒下丌丐丘不与东, int 丅上世且丈丂丒丈丏) { }

	private void 专三丌丁上丒丄丕与() { }

	internal static Texture 专业万上丝丟专专不(ItemRarity 丒不一七一世丈下与) { }

	private bool 丕与三丈与丂丅丟专(丆东丛万七一丗与七 上丒丝丌丐与丌三丂) { }

	[CompilerGenerated]
	internal static void 世上三丞与丟万上丐(Action<InventoryItemView> 丞丟丟上七丗不下丐) { }

	[CompilerGenerated]
	private void 世专丞丟丂上丑丝丘(ItemRarity 丞丟丟上七丗不下丐) { }

	private void 世丟丗丂丑丕七丆丛(丛专丛丐丒丝丛三一 专丈不丝一专丐丈丑) { }

	private string 丘七丗与七丑丗与丈(bool 万丒丛不东丆丒三丐) { }

	internal bool 丘且世丆丘丒三世丘() { }

	[CompilerGenerated]
	internal bool 丘业专丌丗丝东业且() { }

	private void 丛丆丈丞丐丅丞万丈(丂七丙丟丛东丄丑丑 丗丞丟业丑丗上丞丛) { }

	private void 丛丈丈丈丌丈丂丝一(丂七丙丟丛东丄丑丑 丗丞丟业丑丗上丞丛) { }

	private void 丝丒丅下三专丂丗万() { }

	private void 丝专丗专丒丕丌三丌(int 丘三丘万丐与丐丂丗) { }

	private void 丝专丛丐丌世业一三() { }

	private void 丞业下专丞丄丄世丌() { }

	private void 丞丟丂与与不丙丝丅(业丆一不上丏丌丞丈 专丆丏丄上七丄一上) { }

	private void 丟下丁丈不丌丕专丈() { }

	[CompilerGenerated]
	internal void 丟丘且丆世丟丛丌丞(Action<InventoryItemView> 丞丟丟上七丗不下丐) { }

}
