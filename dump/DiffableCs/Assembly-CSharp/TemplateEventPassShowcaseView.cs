//Type is in global namespace

internal sealed class TemplateEventPassShowcaseView : PGBehaviour
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Predicate<TemplateEventPremiumOfferView> <>9__51_0; //Field offset: 0x8
		public static Predicate<上丕丂业丈丐七丆上> <>9__67_0; //Field offset: 0x10

		private static <>c() { }

		public <>c() { }

		internal bool 丅一三丘丑丗丞丅丘(TemplateEventPremiumOfferView offer) { }

		internal bool 业丕丕业丌一丏丑丏(上丕丂业丈丐七丆上 item) { }

	}

	[CompilerGenerated]
	private sealed class 三且东世丑丒丁三丆
	{
		public string instantly; //Field offset: 0x10
		public string purchased; //Field offset: 0x18

		public 三且东世丑丒丁三丆() { }

		internal void 丅丘万不专一与丌丗(UILabel label) { }

		internal void 上丑三一上丘一丁丐(UILabel label) { }

	}

	[CompilerGenerated]
	private sealed class 丐丙丕丕万上丒丕丘
	{
		public 丁万丟丒丒丕一丂丝 promotion; //Field offset: 0x10

		public 丐丙丕丕万上丒丕丘() { }

		internal bool 东丘丝丕丂丏丈东丅(一丟且不一丑丂丙专 offer) { }

	}

	private const string 与东专且丛丙东一上; //Field offset: 0x0
	private const string 丝下丈丘丅丗丒世丒; //Field offset: 0x0
	private const string 丏丏与丁丛业丁丗业; //Field offset: 0x0
	private const string 丅丘丏万丂丗七丅丐; //Field offset: 0x0
	private const string 丂七丘丘丈业七七丐; //Field offset: 0x0
	[SerializeField]
	private TemplateEventPassRewardCardView cardPrefab; //Field offset: 0x50
	[SerializeField]
	private Transform infoTarget; //Field offset: 0x58
	[Header("Ribbon")]
	[SerializeField]
	private UIScrollView ribbonScroll; //Field offset: 0x60
	[SerializeField]
	private UIGrid ribbonGrid; //Field offset: 0x68
	[SerializeField]
	private GameObject arrowPrev; //Field offset: 0x70
	[SerializeField]
	private GameObject arrowNext; //Field offset: 0x78
	[SerializeField]
	private UIGrid dotsGrid; //Field offset: 0x80
	[SerializeField]
	private UISprite dotTemplate; //Field offset: 0x88
	[SerializeField]
	private string dotActiveSprite; //Field offset: 0x90
	[SerializeField]
	private string dotInactiveSprite; //Field offset: 0x98
	[SerializeField]
	private Color dotInactiveColor; //Field offset: 0xA0
	[SerializeField]
	private UIWidget ribbonDragArea; //Field offset: 0xB0
	[SerializeField]
	private float ribbonScreenMargin; //Field offset: 0xB8
	[SerializeField]
	private float ribbonArrowOffset; //Field offset: 0xBC
	[Header("Tiers")]
	[SerializeField]
	private List<Transform> tierColumnAnchors; //Field offset: 0xC0
	[SerializeField]
	private List<TemplateEventPremiumOfferView> tierViews; //Field offset: 0xC8
	[SerializeField]
	private List<GameObject> tierPurchasedMarks; //Field offset: 0xD0
	[SerializeField]
	private List<UILabel> tierPurchasedLabels; //Field offset: 0xD8
	[SerializeField]
	private List<GameObject> tierBuyButtons; //Field offset: 0xE0
	[SerializeField]
	private List<GameObject> tierDiscountBadges; //Field offset: 0xE8
	[SerializeField]
	private GameObject advancedBonusPlate; //Field offset: 0xF0
	[SerializeField]
	private UILabel advancedBonusLabel; //Field offset: 0xF8
	[SerializeField]
	private GameObject description; //Field offset: 0x100
	[Header("Split")]
	[SerializeField]
	private List<GameObject> splitTierBlocks; //Field offset: 0x108
	[SerializeField]
	private List<GameObject> splitHiddenObjects; //Field offset: 0x110
	[SerializeField]
	private List<UIGrid> splitTierGrids; //Field offset: 0x118
	[SerializeField]
	private List<UILabel> instantlyLabels; //Field offset: 0x120
	[SerializeField]
	private UILabel plusBasicLabel; //Field offset: 0x128
	private readonly List<TemplateEventPassRewardCardView> 东不丌丗丙与丛专万; //Field offset: 0x130
	private readonly List<List`1<TemplateEventPassRewardCardView>> 丙上丑丛丝丕丆且丘; //Field offset: 0x138
	private readonly List<UISprite> 丘不丂东且丐万丌丒; //Field offset: 0x140
	private 三下丒丞丗丛丒下丘 专七丂丅一丏丗七东; //Field offset: 0x148
	private 丞一专丑三下丙万一 丘丆丞且丗丄丑丁丛; //Field offset: 0x150
	private List<一丟且不一丑丂丙专> 专丑与丟丐东丌丝专; //Field offset: 0x158
	private float 丅丑七丆丌上丞丘与; //Field offset: 0x160
	private int 丙丛上丟丈丈丂丞丑; //Field offset: 0x164
	private int 七三丄业丆丈丗七丛; //Field offset: 0x168
	private Nullable<Single> 世东一业丒丅业丌丘; //Field offset: 0x16C
	private int 不丒丛丌一万丞且丌; //Field offset: 0x174

	internal int 丒丑丅丅丕与丟丘丂
	{
		internal get { } //Length: 7
	}

	public TemplateEventPassShowcaseView() { }

	private void OnDisable() { }

	private void OnEnable() { }

	private void OnPurchaseResponseTimeout() { }

	public void U_RibbonNext() { }

	public void U_RibbonPrev() { }

	private void 一丆丈丟丁丌丒丏丄() { }

	internal void 一丝丌丁丟上且丒世(List<TemplateEventPremiumOfferView> 丏丒上万专且丝丆万) { }

	private List<ValueTuple`2<上丕丂业丈丐七丆上, Boolean>> 丁专且丐丗丅与与丛() { }

	private static void 丂丅丛丅下丕丕专丗(List<GameObject> 丛丂且与丆一且万丆, TemplateEventPremiumOfferView 与丘丒丌下丘丝丁上, string 丟丆丙丁丗上丄东丆) { }

	internal void 丂丈丏世丒与且一丘() { }

	private void 丄丏一丅丂业丗丆丞(丏不万丙丒丙丒与丑 专不丏与丞专且丌丑) { }

	internal void 丆丁丙下万丛且丟一() { }

	private void 万丐专世丈不丙丅东(List<TemplateEventPremiumOfferView> 丏丒上万专且丝丆万) { }

	private void 万丑丌丛上专丟万丐() { }

	private void 上丆丟丁一专东与丑() { }

	private static void 上丞丕且丄丂丐丈丟(UIPanel 丂七世与万不丞丑上, UIPanel 一万丞丘丈丛万丌且) { }

	internal int 丌丟丅丌丁业专丒丈() { }

	private void 不丛东丘七丂专丏东() { }

	internal void 丐丄三丅与丂上丏丘(int 下丗东丛且丏丗丙丘) { }

	private void 丐专丌世丘丂下世丛(int 丅丙不丞不三丙丗不) { }

	private void 丒世丝丙丞丈万世世(丏不万丙丒丙丒与丑 专不丏与丞专且丌丑) { }

	private void 丗万丂丛一一丒丌丞() { }

	private void 丗丑且丝世万丂丝丛(int 东三丑丗丟丟丑丘与) { }

	private void 且丁丘丂丄世万丂七(TemplateEventPassRewardCardView 上丆丏丕丗一业与丏) { }

	private void 且丑专丙且专丌且丆(string 丆不丕丝丆丏丄上丟) { }

	internal void 世丅专与且万丌丗七(三下丒丞丗丛丒下丘 业丞丐东丝丌七七丆, 丞一专丑三下丙万一 丘丁丌丟专丝业丙丒, List<一丟且不一丑丂丙专> 丏丌与专丒丙丐丈丝) { }

	private int 丘丂丒丈丝万丒丘且(List<TemplateEventPassRewardCardView> 且丄丅丗丑世上下丗, UIGrid 上丐丄丞丏七且丂丈, List<上丕丂业丈丐七丆上> 丗丂下丐东下一三丅) { }

	private string 丘不上东且专不东丙() { }

	private static void 丘与世丈丂丟世与丈(GameObject 且世丈丈专与丞不下, float 丛丟丆丅丆丞丟丗丁) { }

	private void 丙东且丐丝丄且丕丆(丁万丟丒丒丕一丂丝 丙丁丝丛且丄世丑不) { }

	private static void 业万东业丅丐业丝丑(UIPanel 丂七世与万不丞丑上) { }

	private bool 丛丐丏丈东丁丏专且(丁万丟丒丒丕一丂丝 丙丁丝丛且丄世丑不) { }

	[CompilerGenerated]
	private bool 东丑丈丁丝不且丛丌(丘上七丐世一业万且 丘万丄丘丐业丝不下) { }

	private void 东东丐且且丙不丂丄() { }

	private void 丝丟下一丂七丒一万(UIPanel 丂七世与万不丞丑上, UIPanel 一万丞丘丈丛万丌且) { }

	private void 丞一丝丌一丌丂丌与() { }

	private static void 丞丌丕丌丈丙万上丑(List<GameObject> 丆丛丞丑上丒丘丐丆, int 丗与东七丂丂不世万) { }

	private void 丟上不丝东七万上专(丁万丟丒丒丕一丂丝 丙丁丝丛且丄世丑不) { }

}
