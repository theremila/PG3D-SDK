namespace Rilisoft;

public class ClanStockWindow : MonoBehaviour, 丂下丌万丆下七下且, 丙且丐不丙丐专世丐
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Action <>9__32_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal void 丆丐丗七上业世丒丅() { }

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
	private sealed class 丂丂与不丞丑丏七丑
	{
		public Dictionary<三丆丑与世丐丞丏丆, String> defFortitems; //Field offset: 0x10
		public ClanStockWindow <>4__this; //Field offset: 0x18

		public 丂丂与不丞丑丏七丑() { }

		internal bool 上业且丅万丑且业与(ClanItem t) { }

		internal bool 丑与丛丏下一万丑丟(ClanItem i) { }

	}

	[CompilerGenerated]
	private sealed class 丆上与丆丞三七下七
	{
		public ItemRarity rarity; //Field offset: 0x10

		public 丆上与丆丞三七下七() { }

		internal bool 丅与且东丗与丒丄丕(RarityColor i) { }

	}

	[CompilerGenerated]
	private sealed class 丏丗且上下丏丆丞上
	{
		public ClanItem i; //Field offset: 0x10

		public 丏丗且上下丏丆丞上() { }

		internal bool 业丐丁丙世万世万业(ClanItem ii) { }

	}

	[CompilerGenerated]
	private static ClanStockWindow <专业东丑丐丘丈丞丟>k__BackingField; //Field offset: 0x0
	[SerializeField]
	[七世与丄专丌丁七东]
	private List<ClanItem> _allItems; //Field offset: 0x20
	private IDisposable 世丅丘丁丗三丗丄丗; //Field offset: 0x28
	[SerializeField]
	[七世与丄专丌丁七东]
	private List<ClanItem> _existsItems; //Field offset: 0x30
	[SerializeField]
	[七世与丄专丌丁七东]
	private List<ClanItem> _notExistsItems; //Field offset: 0x38
	private bool 七丕丗丏万丅丛丗丁; //Field offset: 0x40
	[CompilerGenerated]
	private Action 专丙丌业万丑丐丑七; //Field offset: 0x48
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

	public event Action 专丙丌业万丑丐丑七
	{
		[CompilerGenerated]
		 add { } //Length: 158
		[CompilerGenerated]
		 remove { } //Length: 158
	}

	public override bool 七丆丐丂一业丁与上
	{
		 get { } //Length: 35
	}

	internal static ClanStockWindow 丒丘丆丒丟丕万东东
	{
		[CompilerGenerated]
		internal get { } //Length: 54
		[CompilerGenerated]
		private set { } //Length: 81
	}

	public ClanStockWindow() { }

	[CompilerGenerated]
	public void add_OnClose(Action 丞丟丟上七丗不下丐) { }

	private void Awake() { }

	public override bool get___InterfaceEnabled() { }

	public void HandleOnFortClicked(object 丂且一丙丅丄丆丕下, EventArgs 三丆专丒丆丙丗丕上) { }

	public void Hide() { }

	public override void HideWindow() { }

	private void OnDisable() { }

	private void OnEnable() { }

	[CompilerGenerated]
	public void remove_OnClose(Action 丞丟丟上七丗不下丐) { }

	public void Show() { }

	public override void ShowWindow() { }

	public void U_HideRequest() { }

	private void 一上丑且业专丝业丒(UIGrid 上丈丕丙上丕丅东丂, List<ClanItem> 且丒丒且丛丐丈丘不) { }

	private void 丆七上丑专丟丁与世() { }

	private void 丈丂丗丙丆丘万下三() { }

	private void 三丄丕丟丕三业丞丝() { }

	private void 上与丝丞丒丏一丂丄(ClanItemView 丄丈下丑丕丟丗且丛) { }

	internal static Color 丏丗丅一丗丁世七业(ItemRarity 丟不世丕丗七丟丘丕) { }

	[CompilerGenerated]
	internal static ClanStockWindow 丑下与丕一丈丅丁丛() { }

	private string 丒三业丒丐丙且丆与(ClanItem 世丅丐丆丘业丂丒丂) { }

	[CompilerGenerated]
	private static void 丗丕丑丞丒世丁丕三(ClanStockWindow 丞丟丟上七丗不下丐) { }

	private void 丕丑丈七丙万不丆丂(UIGrid 上丈丕丙上丕丅东丂, List<ClanItem> 丌丆东丒万丝业丛丘) { }

	private void 丞丑世丙业丂丑丝丈() { }

	private static int 丟丌三丟不丈丐下丛(ClanItem 丄丆丏丒上且丈一不, ClanItem 丆专丆七丛丁丆万丂) { }

}
