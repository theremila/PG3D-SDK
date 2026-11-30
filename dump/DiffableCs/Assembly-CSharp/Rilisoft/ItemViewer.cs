namespace Rilisoft;

public class ItemViewer : MonoBehaviour
{
	internal enum 一丄一丕丏丙且七丝 : int
	{
		none = 0,
		battlePass = 1,
	}

	[CompilerGenerated]
	private sealed class 一丘一丁丆三丈丂世
	{
		public UIPanel panel; //Field offset: 0x10

		public 一丘一丁丆三丈丂世() { }

		internal void 丗丞七丁丙丞丆丘三(UIPanel p) { }

	}

	[CompilerGenerated]
	private sealed class 丁与丘与丂丅丕丛与
	{
		public UIPanel panel; //Field offset: 0x10

		public 丁与丘与丂丅丕丛与() { }

		internal void 丌七东丑丘丐丏丒一(UIPanel p) { }

	}

	internal struct 三丑不丗丙丒丆世上
	{
		public Texture 丅东不丄与丕丗一丌; //Field offset: 0x0
		public string 丗丏丌丄丛丙丆丁丏; //Field offset: 0x8
		public string 七上丐丒万丗丐不丗; //Field offset: 0x10
		public string 丐下丄丆丏世丁一一; //Field offset: 0x18
		public string 丑丈丏丝下丙三丕丘; //Field offset: 0x20

	}

	[CompilerGenerated]
	private sealed class 下丁丏丐丝丟丌丄一
	{
		public ItemViewer <>4__this; //Field offset: 0x10
		public 丂七丙丟丛东丄丑丑 mapItem; //Field offset: 0x18
		public TreasureMapInfoView mapInfo; //Field offset: 0x58

		public 下丁丏丐丝丟丌丄一() { }

		internal void 三丛丛丝丁世丐丐丅() { }

	}

	[CompilerGenerated]
	private sealed class 下世丐且万丁下丝丅
	{
		public string itemTag; //Field offset: 0x10

		public 下世丐且万丁下丝丅() { }

		internal bool 三东与丂一专丙丘丟(东丗丁丙上丒丏丛丈 egg) { }

		internal bool 业丁丐三上丂一七业(上丝与丘丅丕丄丝一 i) { }

		internal bool 丟丘不世东丈丅丑丈(上丝与丘丅丕丄丝一 i) { }

	}

	[CompilerGenerated]
	private sealed class 丗万丕丆上丁丘丈业
	{
		public UIPanel panel; //Field offset: 0x10

		public 丗万丕丆上丁丘丈业() { }

		internal void 专丛世七丄丈世丘丁(UIPanel p) { }

	}

	internal class 丗丟与丁一三丅下丕
	{
		internal 丙世丑东且三上世且 丘且且与万专丝世丁; //Field offset: 0x10
		internal int 丝业一丘三丌专丂丛; //Field offset: 0x18
		internal 丂丞丂东丈丗七万且 丕丅一与丈丒东丟丂; //Field offset: 0x20
		internal 丂七丙丟丛东丄丑丑 丐丑上七与丟不且丂; //Field offset: 0x28
		internal ItemRarity 万丆专丌丝丅上东东; //Field offset: 0x68

		public 丗丟与丁一三丅下丕() { }

	}

	[CompilerGenerated]
	private sealed class 业一丐丆三丝丄丈丑
	{
		public UIPanel panel; //Field offset: 0x10

		public 业一丐丆三丝丄丈丑() { }

		internal void 丌丝业丝丄丂丛东丒(UIPanel p) { }

	}

	[CompilerGenerated]
	private sealed class 丝丛丑丒万丘丟丂丐
	{
		public UIPanel panel; //Field offset: 0x10

		public 丝丛丑丒万丘丟丂丐() { }

		internal void 世与丟丝万丛世上下(UIPanel p) { }

	}

	internal static ItemViewer 下万丝丛业丁一丕丁; //Field offset: 0x0
	internal const string 七丛丝丟丘丏上丄上; //Field offset: 0x0
	internal const string 与七且且丂丙万且三; //Field offset: 0x0
	internal const string 丟与丈万丂不三丝丆; //Field offset: 0x0
	internal const string 且世丄丈丁丞一丐丒; //Field offset: 0x0
	private const string 世万丏丕丂七三丆丁; //Field offset: 0x0
	private static readonly List<ItemViewer> 丕专专三丒与世丒丕; //Field offset: 0x8
	[CompilerGenerated]
	private static Action 三丗丛三且七丆丏丁; //Field offset: 0x10
	[CompilerGenerated]
	private static Action 三万且世丌丝丑丏丁; //Field offset: 0x18
	[SerializeField]
	private GameObject _baseWindow; //Field offset: 0x20
	[SerializeField]
	private UIBasicSprite _itemTexture; //Field offset: 0x28
	[SerializeField]
	private TextGroup _headerText; //Field offset: 0x30
	[SerializeField]
	private TextGroup _itemNameText; //Field offset: 0x38
	[SerializeField]
	private UILabel _itemSubNameLabel; //Field offset: 0x40
	[SerializeField]
	private UILabel _itemDescriptionLabel; //Field offset: 0x48
	[SerializeField]
	private ItemPreviewInArmoryInfoScreen _3dItemPreview; //Field offset: 0x50
	[SerializeField]
	private GameObject _skinPreview; //Field offset: 0x58
	[SerializeField]
	private GameObject _buttonTransitionContainer; //Field offset: 0x60
	[SerializeField]
	private UILabel _buttonTransitionLabel; //Field offset: 0x68
	[SerializeField]
	private GameObject _window; //Field offset: 0x70
	[Header("Modes params")]
	[SerializeField]
	private float _simpleWindowY; //Field offset: 0x78
	[SerializeField]
	private float _battlePassWindowY; //Field offset: 0x7C
	[CompilerGenerated]
	private Action 专业专上万世丏丂丘; //Field offset: 0x80
	private Color 下丞丒丝不一丐不丐; //Field offset: 0x88
	private Color 丘丞世七万丈专丁丅; //Field offset: 0x98
	private Color 丟丁丙万丂下丐丒丅; //Field offset: 0xA8
	private bool 丟丌丙万业丗丗丛丁; //Field offset: 0xB8
	private ArmoryInfoScreenController 丕丞丒七丏东丙业丆; //Field offset: 0xC0
	private PetInfoController 专丅丑丘丙丘丌上丈; //Field offset: 0xC8
	private GameEventExtendedEventInfoView 万丈丘丐丈丌丘丅丁; //Field offset: 0xD0
	private LootBoxInfo 丏丁丏世丌丟丝万丑; //Field offset: 0xD8
	private IDisposable 世丅丘丁丗三丗丄丗; //Field offset: 0xE0
	private bool 七丙丈丂万与丙丆七; //Field offset: 0xE8
	[CompilerGenerated]
	private bool <下丐丅丌丙一上与丂>k__BackingField; //Field offset: 0xE9
	private string 丒丁丅且丌丆世下丕; //Field offset: 0xF0
	private Nullable<CategoryNames> 丆丏丅丙丅丗七下丑; //Field offset: 0xF8
	private bool 丒丕一丛丆不业丄丑; //Field offset: 0x100
	private OfferItemType 东丁下专丝丛丌七丝; //Field offset: 0x104

	public static event Action 三万且世丌丝丑丏丁
	{
		[CompilerGenerated]
		 add { } //Length: 242
		[CompilerGenerated]
		 remove { } //Length: 242
	}

	public static event Action 三丗丛三且七丆丏丁
	{
		[CompilerGenerated]
		 add { } //Length: 242
		[CompilerGenerated]
		 remove { } //Length: 242
	}

	public event Action 专业专上万世丏丂丘
	{
		[CompilerGenerated]
		 add { } //Length: 162
		[CompilerGenerated]
		 remove { } //Length: 162
	}

	private UIBasicSprite 上丒丒丙万与七丛丐
	{
		private get { } //Length: 107
	}

	internal static bool 下丒专七丅丝丕下上
	{
		internal get { } //Length: 99
	}

	public bool 丗丏丁且丞与万专丝
	{
		 get { } //Length: 8
		 set { } //Length: 113
	}

	public bool 世与丗下丟专丟丒丟
	{
		 get { } //Length: 8
		 set { } //Length: 326
	}

	public bool 业下丟七世与七丟三
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 7
	}

	internal UILabel 东丟一丌丌上丁丂丛
	{
		internal get { } //Length: 5
	}

	private static ItemViewer() { }

	public ItemViewer() { }

	[CompilerGenerated]
	public void add_OnHide(Action 丞丟丟上七丗不下丐) { }

	[CompilerGenerated]
	public static void add_OnViewerHided(Action 丞丟丟上七丗不下丐) { }

	[CompilerGenerated]
	public static void add_OnViewerShow(Action 丞丟丟上七丗不下丐) { }

	public static void DevShow(OfferItem 世丅丐丆丘业丂丒丂) { }

	public bool get_DoNotChangeAmbientColor() { }

	public bool get_HideByBack() { }

	[CompilerGenerated]
	public bool get_PossibleBack() { }

	public override void Hide() { }

	private void OnDestroy() { }

	private void OnDisable() { }

	private void OnEnable() { }

	[CompilerGenerated]
	public void remove_OnHide(Action 丞丟丟上七丗不下丐) { }

	[CompilerGenerated]
	public static void remove_OnViewerHided(Action 丞丟丟上七丗不下丐) { }

	[CompilerGenerated]
	public static void remove_OnViewerShow(Action 丞丟丟上七丗不下丐) { }

	public void set_DoNotChangeAmbientColor(bool 丞丟丟上七丗不下丐) { }

	public void set_HideByBack(bool 丞丟丟上七丗不下丐) { }

	[CompilerGenerated]
	public void set_PossibleBack(bool 丞丟丟上七丗不下丐) { }

	public override void SetContent(string 丕丅专丒丗丘七丑三, int 丏三三丁丘丆丈丞不, string 丙七丘丛丄专丙世三, 丗丟与丁一三丅下丕 丑丆专丗丝丙一丝业, bool 丈专丙万丟丒一东丛, OfferItemType 丏下不丏万丏丄东丒, bool 丅丅丂专丂丕丂专东 = true, bool 丄丒丑丁丈丞上丙丈 = false, bool 且丞丛三丗丂丟专业 = false) { }

	public void UI_Move() { }

	private static string 七丑丝丄上丕下世丑(string 丞东丙丄丑丈专丝丆, int 且丌丑丟丟一世不丙) { }

	private void 丈丞丈丕丕世丛丕丐(string 丕丅专丒丗丘七丑三, ArmoryInfoScreenController 丞丒业丘丈上丅一丞) { }

	private static void 三丞东丂丅一丏丁下(ItemViewer 丞不丌丞丄万丛与且) { }

	internal static ItemViewer 上业万丘丆业丑丝丝(string 丙七丘丛丄专丙世三, Transform 丒丆东丆丒七丐丅万, 丂七丙丟丛东丄丑丑 丗丞丟业丑丗上丞丛, 丗丟与丁一三丅下丕 丑丆专丗丝丙一丝业 = null, bool 丂丝丕丕丞丞世三业 = false, bool 万上万万丈丌丄丘丅 = false) { }

	internal static ItemViewer 上业万丘丆业丑丝丝(string 丙七丘丛丄专丙世三, Transform 丒丆东丆丒七丐丅万, 丆东丛万七一丗与七 世丅丐丆丘业丂丒丂, OfferItemType 丏下不丏万丏丄东丒, 丗丟与丁一三丅下丕 丑丆专丗丝丙一丝业 = null, bool 丂丝丕丕丞丞世三业 = false, bool 万上万万丈丌丄丘丅 = false, bool 丗与三丁丌业丅上七 = false) { }

	internal static ItemViewer 上业万丘丆业丑丝丝(string 丙七丘丛丄专丙世三, Transform 丒丆东丆丒七丐丅万, 丆东丛万七一丗与七 世丅丐丆丘业丂丒丂, 丗丟与丁一三丅下丕 丑丆专丗丝丙一丝业 = null, bool 丂丝丕丕丞丞世三业 = false, bool 丈专丙万丟丒一东丛 = false, bool 万上万万丈丌丄丘丅 = false) { }

	internal static ItemViewer 上业万丘丆业丑丝丝(string 丙七丘丛丄专丙世三, Transform 丒丆东丆丒七丐丅万, OfferItem 七丙丑且三业丙业丁, 丗丟与丁一三丅下丕 丑丆专丗丝丙一丝业 = null, bool 丂丝丕丕丞丞世三业 = false, bool 万上万万丈丌丄丘丅 = false) { }

	internal static ItemViewer 上业万丘丆业丑丝丝(string 丙七丘丛丄专丙世三, Transform 丒丆东丆丒七丐丅万, string 丕丅专丒丗丘七丑三, int 丏三三丁丘丆丈丞不 = 0, 丗丟与丁一三丅下丕 丑丆专丗丝丙一丝业 = null, bool 丂丝丕丕丞丞世三业 = false, bool 丈专丙万丟丒一东丛 = false, OfferItemType 丏下不丏万丏丄东丒 = 0, bool 万上万万丈丌丄丘丅 = false, bool 丗与三丁丌业丅上七 = false, bool 丅丅丂专丂丕丂专东 = true, bool 丄丒丑丁丈丞上丙丈 = false) { }

	internal static bool 下丐丅丂丘与东丌下(out ItemViewer 丁丘丅下世丟丑且丐) { }

	internal static bool 丏丈丞不丟丐丝丈丈() { }

	private void 丒三业丄丘万与丟丂() { }

	private UIBasicSprite 丒丟七丐丑丒丘三丞() { }

	private void 且丄丁丄一业丘七世() { }

	private static void 丕不丈丒丄丅下丗丕() { }

	internal static 三丑不丗丙丒丆世上 丕丞万且万万世丒丘(string 丕丅专丒丗丘七丑三, int 丏三三丁丘丆丈丞不 = 1) { }

	internal UILabel 业与丐丅丕丈与丌业() { }

	private void 丛丁丄世丏丒一且丒() { }

	private void 丛丏东丐丌丞丟丈下() { }

}
