namespace Rilisoft;

public class ItemViewer : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class 一丕丄丗丟丛丙丕丂
	{
		public UIPanel panel; //Field offset: 0x10

		public 一丕丄丗丟丛丙丕丂() { }

		internal void 丈丑丑丘丏丂丙丅丝(UIPanel p) { }

	}

	internal class 丁丏与与下丝丐丏三
	{
		internal 万丙丑业七丆丛丐东 丆丆七丑丂丈与与丌; //Field offset: 0x10
		internal int 一丂东丒丂且丆丕丁; //Field offset: 0x18
		internal 丆丐丏东丙丞且丝丛 不丒丒且一上丐丗东; //Field offset: 0x20
		internal 上丕丂业丈丐七丆上 丕一且丝丙一丒丈与; //Field offset: 0x28
		internal ItemRarity 丟业丒丗东丞丟上丐; //Field offset: 0x68

		public 丁丏与与下丝丐丏三() { }

	}

	[CompilerGenerated]
	private sealed class 丆上丐下专下丐万丘
	{
		public UIPanel panel; //Field offset: 0x10

		public 丆上丐下专下丐万丘() { }

		internal void 七丄且下丘东丟丗七(UIPanel p) { }

	}

	internal struct 丈丂世专丙丆万丄丌
	{
		public Texture 丈丐丑业丘东丆不丒; //Field offset: 0x0
		public string 丑丆丁丌三不丕丆丒; //Field offset: 0x8
		public string 丈不业与东丟丟且一; //Field offset: 0x10
		public string 丞七专万丞丐一三丒; //Field offset: 0x18
		public string 丕且上万丗丙下丈丄; //Field offset: 0x20

	}

	[CompilerGenerated]
	private sealed class 三丏东丕丒丐东丞丘
	{
		public ItemViewer <>4__this; //Field offset: 0x10
		public 上丕丂业丈丐七丆上 mapItem; //Field offset: 0x18
		public TreasureMapInfoView mapInfo; //Field offset: 0x58

		public 三丏东丕丒丐东丞丘() { }

		internal void 万七且业专东丂丞丝() { }

	}

	[CompilerGenerated]
	private sealed class 上与上万丟丆七丏丒
	{
		public string itemTag; //Field offset: 0x10

		public 上与上万丟丆七丏丒() { }

		internal bool 丄不且丛丈丟丂丒世(丁下丝丕丞丈不丘与 i) { }

		internal bool 不丌丏丞丟丞丘下丝(丁下丝丕丞丈不丘与 i) { }

		internal bool 丛丕丂丂丛丄丞丙业(丄丛丕上东东丄世丛 egg) { }

	}

	[CompilerGenerated]
	private sealed class 丑七丁世不上丛丙万
	{
		public UIPanel panel; //Field offset: 0x10

		public 丑七丁世不上丛丙万() { }

		internal void 丟丟丁丗业业专丂丅(UIPanel p) { }

	}

	[CompilerGenerated]
	private sealed class 丗丄丙丂丁丕丕丐丟
	{
		public UIPanel panel; //Field offset: 0x10

		public 丗丄丙丂丁丕丕丐丟() { }

		internal void 丄丆丒万丞丌丏七与(UIPanel p) { }

	}

	[CompilerGenerated]
	private sealed class 丝丞丂世丘三丂丙东
	{
		public UIPanel panel; //Field offset: 0x10

		public 丝丞丂世丘三丂丙东() { }

		internal void 丘丈与丅丗丒丒丝丈(UIPanel p) { }

	}

	internal enum 丞丕丄丟丈丞丁丕丑 : int
	{
		none = 0,
		battlePass = 1,
	}

	internal static ItemViewer 上业三三专丝世业世; //Field offset: 0x0
	internal const string 且丁丝丗丒丈丂丕一; //Field offset: 0x0
	internal const string 不专丗丌丙丅丁专世; //Field offset: 0x0
	internal const string 丄丞丈世与下丝万丙; //Field offset: 0x0
	internal const string 丅不丕丛丟一丆下丆; //Field offset: 0x0
	private const string 丅万下一丒丙丒丄丁; //Field offset: 0x0
	private static readonly List<ItemViewer> 世万专丂业丐丌丆丅; //Field offset: 0x8
	[CompilerGenerated]
	private static Action 七七三不与专万万且; //Field offset: 0x10
	[CompilerGenerated]
	private static Action 且丒业丛丝万业丒万; //Field offset: 0x18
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
	private Action 丝世丑丝不丝且一丏; //Field offset: 0x80
	private Color 丞丐下东下丑丂丟业; //Field offset: 0x88
	private Color 万下丕丒业丞丈不专; //Field offset: 0x98
	private Color 七丌东七世丑业一丑; //Field offset: 0xA8
	private bool 丂丄丌丝三丂丐世且; //Field offset: 0xB8
	private ArmoryInfoScreenController 丏丄丕丛丙一丐与丕; //Field offset: 0xC0
	private PetInfoController 丞丞丛丌上丈丐上世; //Field offset: 0xC8
	private GameEventExtendedEventInfoView 丝丈且丏丕业丏丌丙; //Field offset: 0xD0
	private LootBoxInfo 丛丙丅业专不丘丘丕; //Field offset: 0xD8
	private IDisposable 专上业且专丐专一丄; //Field offset: 0xE0
	private bool 丛丟下业丁丁丗丄丛; //Field offset: 0xE8
	[CompilerGenerated]
	private bool <丌丌世且丅下三专丞>k__BackingField; //Field offset: 0xE9
	private string 丑与丘东世三丂不丐; //Field offset: 0xF0
	private Nullable<CategoryNames> 不且丈丕不丙丗丏丙; //Field offset: 0xF8
	private bool 不与丏丄三丂东丑世; //Field offset: 0x100
	private OfferItemType 下与丂丑丗丗丘丑丈; //Field offset: 0x104

	public static event Action 七七三不与专万万且
	{
		[CompilerGenerated]
		 add { } //Length: 242
		[CompilerGenerated]
		 remove { } //Length: 242
	}

	public static event Action 且丒业丛丝万业丒万
	{
		[CompilerGenerated]
		 add { } //Length: 242
		[CompilerGenerated]
		 remove { } //Length: 242
	}

	public event Action 丝世丑丝不丝且一丏
	{
		[CompilerGenerated]
		 add { } //Length: 162
		[CompilerGenerated]
		 remove { } //Length: 162
	}

	public bool 丂专丒不丏一与一且
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 7
	}

	private UIBasicSprite 丄丄丑丄丟丌丗丛丙
	{
		private get { } //Length: 107
	}

	public bool 万七下下丂上上丄一
	{
		 get { } //Length: 8
		 set { } //Length: 113
	}

	internal static bool 丈丌世丞丞世丅世世
	{
		internal get { } //Length: 99
	}

	internal UILabel 专万丆丟丗丁上丕丙
	{
		internal get { } //Length: 5
	}

	public bool 丕丈与不三丅下丈丗
	{
		 get { } //Length: 8
		 set { } //Length: 326
	}

	private static ItemViewer() { }

	public ItemViewer() { }

	[CompilerGenerated]
	public void add_OnHide(Action 丞丟丙丅下万丒丙七) { }

	[CompilerGenerated]
	public static void add_OnViewerHided(Action 丞丟丙丅下万丒丙七) { }

	[CompilerGenerated]
	public static void add_OnViewerShow(Action 丞丟丙丅下万丒丙七) { }

	public static void DevShow(OfferItem 万丙且丕丑丛丕下下) { }

	public bool get_DoNotChangeAmbientColor() { }

	public bool get_HideByBack() { }

	[CompilerGenerated]
	public bool get_PossibleBack() { }

	public override void Hide() { }

	private void OnDestroy() { }

	private void OnDisable() { }

	private void OnEnable() { }

	[CompilerGenerated]
	public void remove_OnHide(Action 丞丟丙丅下万丒丙七) { }

	[CompilerGenerated]
	public static void remove_OnViewerHided(Action 丞丟丙丅下万丒丙七) { }

	[CompilerGenerated]
	public static void remove_OnViewerShow(Action 丞丟丙丅下万丒丙七) { }

	public void set_DoNotChangeAmbientColor(bool 丞丟丙丅下万丒丙七) { }

	public void set_HideByBack(bool 丞丟丙丅下万丒丙七) { }

	[CompilerGenerated]
	public void set_PossibleBack(bool 丞丟丙丅下万丒丙七) { }

	public override void SetContent(string 丙不业世丁丝丒丟下, int 且丁丏且丅业丆丛丂, string 丞丅丏世丞丞一丌丄, 丁丏与与下丝丐丏三 万丈且不世业不丌丕, bool 丆丕丒丝三丑世丑丐, OfferItemType 与七丌上丑丆丏丘丁, bool 丈丁下丘丂东丆三业 = true, bool 世丂丘三上一丒万丞 = false, bool 东丘三丟丐丛东丏不 = false) { }

	public void UI_Move() { }

	internal static ItemViewer 丂三丁丗丘丛与下丁(string 丞丅丏世丞丞一丌丄, Transform 万丛丄丝且丅丒丂丑, string 丙不业世丁丝丒丟下, int 且丁丏且丅业丆丛丂 = 0, 丁丏与与下丝丐丏三 万丈且不世业不丌丕 = null, bool 不丐丝丟丗丛丘丗丄 = false, bool 丆丕丒丝三丑世丑丐 = false, OfferItemType 与七丌上丑丆丏丘丁 = 0, bool 与丈下丗上丁与丟下 = false, bool 丄丁且丄丒丆且丑丐 = false, bool 丈丁下丘丂东丆三业 = true, bool 世丂丘三上一丒万丞 = false) { }

	internal static ItemViewer 丂三丁丗丘丛与下丁(string 丞丅丏世丞丞一丌丄, Transform 万丛丄丝且丅丒丂丑, 上丕丂业丈丐七丆上 丗下一东丒丟丙七东, 丁丏与与下丝丐丏三 万丈且不世业不丌丕 = null, bool 不丐丝丟丗丛丘丗丄 = false, bool 与丈下丗上丁与丟下 = false) { }

	internal static ItemViewer 丂三丁丗丘丛与下丁(string 丞丅丏世丞丞一丌丄, Transform 万丛丄丝且丅丒丂丑, 丟七世丄一世一丘上 万丙且丕丑丛丕下下, 丁丏与与下丝丐丏三 万丈且不世业不丌丕 = null, bool 不丐丝丟丗丛丘丗丄 = false, bool 丆丕丒丝三丑世丑丐 = false, bool 与丈下丗上丁与丟下 = false) { }

	internal static ItemViewer 丂三丁丗丘丛与下丁(string 丞丅丏世丞丞一丌丄, Transform 万丛丄丝且丅丒丂丑, OfferItem 丏丅丙丐丐丗业上丐, 丁丏与与下丝丐丏三 万丈且不世业不丌丕 = null, bool 不丐丝丟丗丛丘丗丄 = false, bool 与丈下丗上丁与丟下 = false) { }

	internal static ItemViewer 丂三丁丗丘丛与下丁(string 丞丅丏世丞丞一丌丄, Transform 万丛丄丝且丅丒丂丑, 丟七世丄一世一丘上 万丙且丕丑丛丕下下, OfferItemType 与七丌上丑丆丏丘丁, 丁丏与与下丝丐丏三 万丈且不世业不丌丕 = null, bool 不丐丝丟丗丛丘丗丄 = false, bool 与丈下丗上丁与丟下 = false, bool 丄丁且丄丒丆且丑丐 = false) { }

	internal static bool 七世东东丞丕丈三丏(out ItemViewer 丂丛三丁万上丕丁丝) { }

	private void 万世专丒丌与丒丑不() { }

	private void 三丘且丑丞丙不世丆() { }

	private void 上丆丈丏万世丏丈丂() { }

	internal static 丈丂世专丙丆万丄丌 下上丞万丕七丘业丆(string 丙不业世丁丝丒丟下, int 且丁丏且丅业丆丛丂 = 1) { }

	internal UILabel 丐不丙丘下丈丛丐丛() { }

	private static string 专丄丟丐丌丐世丑丂(string 丕丑丂丛业丅东丐丙, int 丗丟世下不不丂丄丁) { }

	private static void 专与丌与丏专三丑不() { }

	private void 且丁丝丅丟丈丘一世(string 丙不业世丁丝丒丟下, ArmoryInfoScreenController 丈业与丘丈专丂东东) { }

	private static void 且七丑下万七丆下一(ItemViewer 丑七业丕七世丈丆一) { }

	private UIBasicSprite 丘下丛丕下丒丐丗丏() { }

	internal static bool 业与东丒丄丗丏丟丑() { }

	private void 丞丒丕丟丐世丄一且() { }

}
