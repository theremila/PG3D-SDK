namespace Rilisoft;

public class ClanStockWindow : MonoBehaviour, 丝丆专丄丂七一丆丟, 丛丘不丐丑丆丒专下
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Action <>9__32_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal void 丂丑丂不丏不丁丅丏() { }

	}

	internal class RarityColor
	{
		[SerializeField]
		public Color Color; //Field offset: 0x10
		[SerializeField]
		internal ItemRarity Rarity; //Field offset: 0x20

		public RarityColor() { }

	}

	[CompilerGenerated]
	private sealed class 七丌不丑与东丕与丄
	{
		public ItemRarity rarity; //Field offset: 0x10

		public 七丌不丑与东丕与丄() { }

		internal bool 三且三丒三下专丗丅(RarityColor i) { }

	}

	[CompilerGenerated]
	private sealed class 万且专丏丗世下下丁
	{
		public ClanItem i; //Field offset: 0x10

		public 万且专丏丗世下下丁() { }

		internal bool 东丘丂业世业七丘丌(ClanItem ii) { }

	}

	[CompilerGenerated]
	private sealed class 业丐丅上丂丙丁丈三
	{
		public Dictionary<丏一七丁丞丈丈丞业, String> defFortitems; //Field offset: 0x10
		public ClanStockWindow <>4__this; //Field offset: 0x18

		public 业丐丅上丂丙丁丈三() { }

		internal bool 且业与丆丛丒三世七(ClanItem t) { }

		internal bool 丙七丒下专业丕丕丝(ClanItem i) { }

	}

	[CompilerGenerated]
	private static ClanStockWindow <丛三七七丛世世丆丏>k__BackingField; //Field offset: 0x0
	[SerializeField]
	[丐丂丅东东丂丂丄丆]
	private List<ClanItem> _allItems; //Field offset: 0x20
	private IDisposable 专上业且专丐专一丄; //Field offset: 0x28
	[SerializeField]
	[丐丂丅东东丂丂丄丆]
	private List<ClanItem> _existsItems; //Field offset: 0x30
	[SerializeField]
	[丐丂丅东东丂丂丄丆]
	private List<ClanItem> _notExistsItems; //Field offset: 0x38
	private bool 丝丆下丆丑丘且下丟; //Field offset: 0x40
	[CompilerGenerated]
	private Action 丕与下丏丛丛丆一丁; //Field offset: 0x48
	[SerializeField]
	private UITable _table; //Field offset: 0x50
	[SerializeField]
	private UIScrollView _scroll; //Field offset: 0x58
	[SerializeField]
	private UIWidget _headerFirst; //Field offset: 0x60
	[SerializeField]
	private UIWidget _headerSecond; //Field offset: 0x68
	[SerializeField]
	private UIGrid _gridFirst; //Field offset: 0x70
	[SerializeField]
	private UIGrid _gridSecond; //Field offset: 0x78
	[SerializeField]
	private List<RarityColor> _rarityColors; //Field offset: 0x80
	[SerializeField]
	private UIButton btnFort; //Field offset: 0x88

	public event Action 丕与下丏丛丛丆一丁
	{
		[CompilerGenerated]
		 add { } //Length: 158
		[CompilerGenerated]
		 remove { } //Length: 158
	}

	internal static ClanStockWindow 丑一三丏不丞上丅万
	{
		[CompilerGenerated]
		internal get { } //Length: 54
		[CompilerGenerated]
		private set { } //Length: 81
	}

	public override bool 丝丈丌丞一丆下丄丑
	{
		 get { } //Length: 35
	}

	public ClanStockWindow() { }

	[CompilerGenerated]
	public void add_OnClose(Action 丞丟丙丅下万丒丙七) { }

	private void Awake() { }

	public override bool get___InterfaceEnabled() { }

	public void HandleOnFortClicked(object 丑丝东不且丂七且丞, EventArgs 丝一丒丙丕丄一丙丙) { }

	public void Hide() { }

	public override void HideWindow() { }

	private void OnDisable() { }

	private void OnEnable() { }

	[CompilerGenerated]
	public void remove_OnClose(Action 丞丟丙丅下万丒丙七) { }

	public void Show() { }

	public override void ShowWindow() { }

	public void U_HideRequest() { }

	private void 万丒丛丑专丒丂丌丗(UIGrid 上丐丄丞丏七且丂丈, List<ClanItem> 丙万七丅与丄一丝丞) { }

	private void 万丗专与一业业丛世(UIGrid 上丐丄丞丏七且丂丈, List<ClanItem> 与万丒东东丗丕下丑) { }

	private void 上上与丛专丏丒丆业() { }

	private string 上丞丏丐丈丆业世丐(ClanItem 万丙且丕丑丛丕下下) { }

	[CompilerGenerated]
	internal static ClanStockWindow 丌丗丆丌不丑丝世下() { }

	[CompilerGenerated]
	private static void 丌且丏丗且丞丐丟东(ClanStockWindow 丞丟丙丅下万丒丙七) { }

	private void 丐丌丏丁丏丘丕丈丄() { }

	private static int 丑且丝丛丑丂丑丄丑(ClanItem 丅丝三丐世丒丂丈一, ClanItem 且丗丑丁万不不丐上) { }

	private void 丒丁万丄与丕一专丆() { }

	internal static Color 丒丄丑丁丏丌丝且丟(ItemRarity 下丐丆且丆与丝丁上) { }

	private void 专上七专丕丌专丌东(ClanItemView 丘丁丌丟专丝业丙丒) { }

	private void 丕世丌丅一三丑丄丆() { }

}
