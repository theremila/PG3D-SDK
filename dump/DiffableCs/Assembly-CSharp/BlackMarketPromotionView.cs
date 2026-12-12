//Type is in global namespace

internal sealed class BlackMarketPromotionView : StorePromotionView
{
	internal enum 丟东一一且丑丅丂丁 : int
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
	private static Action<BlackMarketPromotionView> 东东丙东一丛世丗丝; //Field offset: 0x0
	[CompilerGenerated]
	private 丟丗七丛不万丟下业 <七丙丞丈丛丑三丛丌>k__BackingField; //Field offset: 0x110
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
	private 丟东一一且丑丅丂丁 不丗丕丁一世与丑丕; //Field offset: 0x1A8
	private 丟东一一且丑丅丂丁 丙且丙三世丐丙业东; //Field offset: 0x1AC

	internal static event Action<BlackMarketPromotionView> 东东丙东一丛世丗丝
	{
		[CompilerGenerated]
		internal add { } //Length: 215
		[CompilerGenerated]
		internal remove { } //Length: 215
	}

	internal 丟丗七丛不万丟下业 丝三一丅丏丙丗丝丂
	{
		[CompilerGenerated]
		internal get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public BlackMarketPromotionView() { }

	public 丟东一一且丑丅丂丁 GetCurrentUiState() { }

	public virtual void Setup(丁万丟丒丒丕一丂丝 丙丁丝丛且丄世丑不) { }

	public void StupLinksView() { }

	public void ToggleRefreshGlow(bool 一丕丝且丌业丕不业) { }

	public void U_ShowLockedByRank() { }

	[CompilerGenerated]
	internal 丟丗七丛不万丟下业 丂丘丅丝丒七丟下丙() { }

	[CompilerGenerated]
	internal static void 丆丌上丞丑万丄专丐(Action<BlackMarketPromotionView> 丞丟丙丅下万丒丙七) { }

	private void 上且与丙三七万世丞(InventoryItemView 丕世上丌丆丌丑丆且) { }

	private void 上丙丁不丅三丒丛丗() { }

	[CompilerGenerated]
	private void 下丁丒丛七东丄专不(丟丗七丛不万丟下业 丞丟丙丅下万丒丙七) { }

	private void 下丝与丙丄七丛上丛() { }

	private void 丐丄上业丞丐丏丄一() { }

	private void 丑丂丅丐七下丈丕丁() { }

	private void 丑丈丘丛三丏下丅七() { }

	internal virtual bool 丒丁万丄与丕一专丆() { }

	[CompilerGenerated]
	internal static void 丕与三丁七丕丅丄且(Action<BlackMarketPromotionView> 丞丟丙丅下万丒丙七) { }

	private void 丝业丛丈下丄丅丅丏() { }

	private void 丞丝丟丒世世丈三丒() { }

}
