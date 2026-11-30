namespace Rilisoft;

public class BuyCraftDetailsWindow : BuySpecialCurrenciesWindowBase
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Action<DetailsIcons> <>9__20_0; //Field offset: 0x8
		public static Func<GameCurrencyData, GameCurrencyData, Boolean> <>9__25_0; //Field offset: 0x10

		private static <>c() { }

		public <>c() { }

		internal void 丕上且业万丏丆丛丗(DetailsIcons x) { }

		internal bool 丘丌丙丂丐丁丏丄丒(GameCurrencyData d1, GameCurrencyData d2) { }

	}

	[CompilerGenerated]
	private sealed class 丏丙一丄下业丈东丘
	{
		public BuyCraftDetailsWindow <>4__this; //Field offset: 0x10
		public CraftDetailsView view; //Field offset: 0x18

		public 丏丙一丄下业丈东丘() { }

		internal void 下丆一丂丛丐丄丝丐() { }

	}

	internal enum 丒丁与丏丗世丐丁东 : int
	{
		None = 0,
		FortItem = 1,
		ClanWeapon = 2,
		EventItem = 3,
		RoyalItem = 4,
		PetCards = 5,
	}

	internal enum 丘丘丞七丗丑丙丒丈 : int
	{
		FortCraftItem = 0,
		WeaponCraft = 1,
		RoyalCraft = 2,
		PetCards = 3,
	}

	private static 丒丁与丏丗世丐丁东 丒万丂丐万业丕丝丛; //Field offset: 0x0
	private static 丘丘丞七丗丑丙丒丈 专丁业丗丙丞丕下与; //Field offset: 0x4
	private static BuyCraftDetailsWindow 丄丕三不丂丟丝丌东; //Field offset: 0x8
	[SerializeField]
	private List<DetailsIcons> _iconVariants; //Field offset: 0x38
	[SerializeField]
	private List<CraftDetailsView> _views; //Field offset: 0x40
	[SerializeField]
	private UILabel header; //Field offset: 0x48
	[SerializeField]
	private List<UILabel> _windowNameLabels; //Field offset: 0x50
	[CompilerGenerated]
	private string <不丝且丗丌丌七不丑>k__BackingField; //Field offset: 0x58
	private List<GameCurrencyData> 丁丈丘东专业丂丆丈; //Field offset: 0x60

	public private string 丄上万丛丁丆丟丗丗
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	internal static BuyCraftDetailsWindow 丅丛专丏业世丒与万
	{
		internal get { } //Length: 79
	}

	public List<CraftDetailsView> 丝丆丝世丁丅丗不丐
	{
		 get { } //Length: 5
	}

	private static BuyCraftDetailsWindow() { }

	public BuyCraftDetailsWindow() { }

	[CompilerGenerated]
	public string get_ItemTag() { }

	public List<CraftDetailsView> get_Views() { }

	public virtual void U_Hide() { }

	public bool UpdateView() { }

	private bool 一丑专丞丏且万丌丂(GameCurrencyData 丗不专下丒丗丞丝丄) { }

	private void 丁东丗且丂丁东上七(丒丁与丏丗世丐丁东 丄业丒丕丅不与丝与) { }

	private bool 丂万丆丂丞丈丗且丁(GameCurrencyData 丑业丟且丘丄专丟丞, GameCurrencyData 丞丗丄三丛丘三丞丙) { }

	private bool 丂丌丂丌丂丕丞不且(GameCurrencyData 丗不专下丒丗丞丝丄) { }

	private bool 七世东丛七丈下且丕(GameCurrencyData 丑业丟且丘丄专丟丞, GameCurrencyData 丞丗丄三丛丘三丞丙) { }

	private List<丂七丙丟丛东丄丑丑> 丈丛丝且世丕世与丆(string 丟东不万上不丌丆且, int 且丞东丈丆丟专丙丛) { }

	private bool 上业万丘丆业丑丝丝(string 丕丅专丒丗丘七丑三, List<GameCurrencyData> 丂丙丅丒下丛不丗丄) { }

	internal static bool 上业万丘丆业丑丝丝(Transform 三丁丝丒丗丙且专丞, string 丕丅专丒丗丘七丑三, List<GameCurrencyData> 丂丙丅丒下丛不丗丄, 丘丘丞七丗丑丙丒丈 东上业丞丂丕一丕丌, 丒丁与丏丗世丐丁东 丄业丒丕丅不与丝与) { }

	private bool 丌丄三业丆丌丈下七(GameCurrencyData 丑业丟且丘丄专丟丞, GameCurrencyData 丞丗丄三丛丘三丞丙) { }

	internal static BuyCraftDetailsWindow 不丒丌丝丘专下丐东() { }

	private void 与业丄丛丏与世丙丌(CraftDetailsView 丄丈下丑丕丟丗且丛) { }

	private void 丏不丗丏丟丟丁东丅(GameCurrencyData 三丘下三丕丐七东丆, string 丟东不万上不丌丆且) { }

	private List<丂七丙丟丛东丄丑丑> 丏业不丂丞丏丏下丁(string 丟东不万上不丌丆且, int 东世与下丑业万丑丏) { }

	private Func<GameCurrencyData, GameCurrencyData, Boolean> 丐世丆丈丆万下丄丂(丘丘丞七丗丑丙丒丈 东上业丞丂丕一丕丌) { }

	[CompilerGenerated]
	private void 丑与丑世丌丏丞三业(string 丞丟丟上七丗不下丐) { }

}
