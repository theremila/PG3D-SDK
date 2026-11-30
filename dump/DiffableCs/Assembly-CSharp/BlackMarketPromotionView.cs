//Type is in global namespace

internal sealed class BlackMarketPromotionView : StorePromotionView
{
	internal enum 丟与丙三丙丁业丞丆 : int
	{
		None = 0,
		Purchased = 1,
		NotPurchased = 2,
		LockedByLevel = 3,
		LockedByRank = 4,
		LockedByLinks = 5,
		InEventLoop = 6,
	}

	[CompilerGenerated]
	private static Action<BlackMarketPromotionView> 丕世丐丁丟丛东丙不; //Field offset: 0x0
	[CompilerGenerated]
	private 专下丛丘三丌丆不与 <三丐下丙丟丐七丞上>k__BackingField; //Field offset: 0x110
	[Header("Black Market View Settings")]
	[SerializeField]
	private BlackMarketPromorionLinkView link_BottomForward; //Field offset: 0x118
	[SerializeField]
	private BlackMarketPromorionLinkView link_Forward; //Field offset: 0x120
	[SerializeField]
	private BlackMarketPromorionLinkView link_Down; //Field offset: 0x128
	[SerializeField]
	private List<UILabel> levelRequired; //Field offset: 0x130
	[SerializeField]
	private GameObject refreshGlow; //Field offset: 0x138
	[SerializeField]
	private ItemCountView countView; //Field offset: 0x140
	[Header("State_Purchased")]
	[SerializeField]
	private GameObject state_Purchased; //Field offset: 0x148
	[Header("State_NotPurchased")]
	[SerializeField]
	private GameObject state_NotPurchased; //Field offset: 0x150
	[SerializeField]
	private UILabel blackMarketPoints; //Field offset: 0x158
	[SerializeField]
	private GameObject blackMarketPointsHolder; //Field offset: 0x160
	[SerializeField]
	private GameObject inEventStore; //Field offset: 0x168
	[Header("State_LockedByLevel")]
	[SerializeField]
	private GameObject state_LockedByLevel; //Field offset: 0x170
	[SerializeField]
	private UILabel bmLevelLabel; //Field offset: 0x178
	[Header("State_LockedByRank")]
	[SerializeField]
	private GameObject state_LockedByRank; //Field offset: 0x180
	[SerializeField]
	private UISprite rankIcon; //Field offset: 0x188
	[SerializeField]
	private UILabel clanRankLabel; //Field offset: 0x190
	[Header("State_LockedByLinks")]
	[SerializeField]
	private GameObject state_LockedByLinks; //Field offset: 0x198
	[SerializeField]
	private UILabel lokedByLinksLabel; //Field offset: 0x1A0
	private 丟与丙三丙丁业丞丆 与业丆丟丆丝世东业; //Field offset: 0x1A8
	private 丟与丙三丙丁业丞丆 丁丏丟丕万丝与丒丟; //Field offset: 0x1AC

	internal static event Action<BlackMarketPromotionView> 丕世丐丁丟丛东丙不
	{
		[CompilerGenerated]
		internal add { } //Length: 215
		[CompilerGenerated]
		internal remove { } //Length: 215
	}

	internal 专下丛丘三丌丆不与 下丝不丑丏丄丙丕丝
	{
		[CompilerGenerated]
		internal get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public BlackMarketPromotionView() { }

	public 丟与丙三丙丁业丞丆 GetCurrentUiState() { }

	public virtual void Setup(丌与丁丆丞丂下一丙 三丏丌丁上丟且丁丈) { }

	public void StupLinksView() { }

	public void ToggleRefreshGlow(bool 下丛万丄丈一丗丘丕) { }

	public void U_ShowLockedByRank() { }

	private void 一业丟与与丘业世不() { }

	[CompilerGenerated]
	internal static void 七三丑丌上丘丈丆丐(Action<BlackMarketPromotionView> 丞丟丟上七丗不下丐) { }

	private void 万丏丄不且与丒丄丛() { }

	internal virtual bool 三丄丕丟丕三业丞丝() { }

	private void 三东丒三万三丕业世() { }

	private void 下世专丄丏不且世丗() { }

	private void 丌丗七专丟丈丘丌业() { }

	[CompilerGenerated]
	internal 专下丛丘三丌丆不与 与丒丒专与业丆丝世() { }

	private void 专一丘丙丞丘丕丝丝() { }

	private void 丕世丆东一且万丞丁() { }

	[CompilerGenerated]
	internal static void 世上三丞与丟万上丐(Action<BlackMarketPromotionView> 丞丟丟上七丗不下丐) { }

	[CompilerGenerated]
	private void 业丒丈丐业世丟丌业(专下丛丘三丌丆不与 丞丟丟上七丗不下丐) { }

	private void 东丕丏丅不丕丒丁业(InventoryItemView 且丄丐丄丒丌东丙万) { }

}
