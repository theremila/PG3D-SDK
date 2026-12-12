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

		internal void 丏且丒丂丒丛业且丘(DetailsIcons x) { }

		internal bool 丕七丙不丅丐业世丒(GameCurrencyData d1, GameCurrencyData d2) { }

	}

	internal enum 丅下丐丌三业丟丟专 : int
	{
		FortCraftItem = 0,
		WeaponCraft = 1,
		RoyalCraft = 2,
		PetCards = 3,
	}

	internal enum 不丂丕七丁一丐丘丘 : int
	{
		None = 0,
		FortItem = 1,
		ClanWeapon = 2,
		EventItem = 3,
		RoyalItem = 4,
		PetCards = 5,
	}

	[CompilerGenerated]
	private sealed class 专丌七与下丛丘丘丌
	{
		public BuyCraftDetailsWindow <>4__this; //Field offset: 0x10
		public CraftDetailsView view; //Field offset: 0x18

		public 专丌七与下丛丘丘丌() { }

		internal void 不丒上丆丆上丂世丙() { }

	}

	private static 不丂丕七丁一丐丘丘 下丐不丙丈万丐丘且; //Field offset: 0x0
	private static 丅下丐丌三业丟丟专 三丌东不丞丝丌专丄; //Field offset: 0x4
	private static BuyCraftDetailsWindow 丂一丅丅丞丅丈丛与; //Field offset: 0x8
	[SerializeField]
	private List<DetailsIcons> _iconVariants; //Field offset: 0x38
	[SerializeField]
	private List<CraftDetailsView> _views; //Field offset: 0x40
	[SerializeField]
	private UILabel header; //Field offset: 0x48
	[SerializeField]
	private List<UILabel> _windowNameLabels; //Field offset: 0x50
	[CompilerGenerated]
	private string <丗丆丙世丄丕丙一丄>k__BackingField; //Field offset: 0x58
	private List<GameCurrencyData> 下丗三与一丏万业丈; //Field offset: 0x60

	internal static BuyCraftDetailsWindow 一丝丐七丘丞丞丐丄
	{
		internal get { } //Length: 79
	}

	public List<CraftDetailsView> 丑丆业丄丞丗一三丐
	{
		 get { } //Length: 5
	}

	public private string 丒七丌东不丒不上七
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	private static BuyCraftDetailsWindow() { }

	public BuyCraftDetailsWindow() { }

	[CompilerGenerated]
	public string get_ItemTag() { }

	public List<CraftDetailsView> get_Views() { }

	public virtual void U_Hide() { }

	public bool UpdateView() { }

	internal static bool 丂三丁丗丘丛与下丁(Transform 万下专丙且丙丌不丁, string 丙不业世丁丝丒丟下, List<GameCurrencyData> 丞丄丁丛丂世七丏专, 丅下丐丌三业丟丟专 丒丞三丘且丗丕丂七, 不丂丕七丁一丐丘丘 丞三万丂三世丐丞上) { }

	private bool 丂三丁丗丘丛与下丁(string 丙不业世丁丝丒丟下, List<GameCurrencyData> 丞丄丁丛丂世七丏专) { }

	private void 丅专业且业下上丟丞(GameCurrencyData 丙丌丟丙且丙下丟丆, string 丂不七丄世万丁丆世) { }

	private bool 万东东丑丄丛丗一丟(GameCurrencyData 上丗丝万七丅丏万且) { }

	private bool 丈丒丏丒世不一七丈(GameCurrencyData 丗丆七上丏丁丈丗丌, GameCurrencyData 丘上丂丒丟丛下丘丆) { }

	private List<上丕丂业丈丐七丆上> 三丂丕丈东上业三丐(string 丂不七丄世万丁丆世, int 且丙丄丟丕与丆丆上) { }

	private bool 三不丄七东七世一丌(GameCurrencyData 丗丆七上丏丁丈丗丌, GameCurrencyData 丘上丂丒丟丛下丘丆) { }

	private bool 上丈丂七丌且丁丒万(GameCurrencyData 上丗丝万七丅丏万且) { }

	private void 下三不丂丏业丟丅丒(不丂丕七丁一丐丘丘 丞三万丂三世丐丞上) { }

	private List<上丕丂业丈丐七丆上> 专丘丈一一七丗且下(string 丂不七丄世万丁丆世, int 不丕业世丗业万丏丁) { }

	[CompilerGenerated]
	private void 丕丞专万丅且三七丟(string 丞丟丙丅下万丒丙七) { }

	private Func<GameCurrencyData, GameCurrencyData, Boolean> 世丌业且丑丗丄丁丑(丅下丐丌三业丟丟专 丒丞三丘且丗丕丂七) { }

	private void 东丄丌丝丏万世业东(CraftDetailsView 丘丁丌丟专丝业丙丒) { }

	internal static BuyCraftDetailsWindow 丞丅丏丄不上丐丗一() { }

	private bool 丟世丄丛丙丏丙丗世(GameCurrencyData 丗丆七上丏丁丈丗丌, GameCurrencyData 丘上丂丒丟丛下丘丆) { }

}
