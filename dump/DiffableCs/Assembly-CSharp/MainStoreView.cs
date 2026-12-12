//Type is in global namespace

internal sealed class MainStoreView : PGBehaviour
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<万丐东丗下世丅丗丄, Boolean> <>9__81_0; //Field offset: 0x8
		public static Func<丐世且东丐一丛丂丐, Boolean> <>9__81_1; //Field offset: 0x10
		public static Func<丐世且东丐一丛丂丐, Boolean> <>9__81_2; //Field offset: 0x18

		private static <>c() { }

		public <>c() { }

		internal bool 丅东且东丙丅丂业一(丐世且东丐一丛丂丐 x) { }

		internal bool 万丟丗丑丙上下丙丟(丐世且东丐一丛丂丐 value) { }

		internal bool 上丁三丏丞丂丅丛丈(万丐东丗下世丅丗丄 sec) { }

	}

	public class MainStoreTypeSettings
	{
		public string type; //Field offset: 0x10
		public List<GameObject> objectsToEnable; //Field offset: 0x18
		public string headerKey; //Field offset: 0x20

		public MainStoreTypeSettings() { }

	}

	[CompilerGenerated]
	private sealed class 一上丏丂丅下不丝丑
	{
		public 万丐东丗下世丅丗丄 section; //Field offset: 0x10

		public 一上丏丂丅下不丝丑() { }

		internal bool 丅丐丆东丘与丟万业(MainStoreSectionView x) { }

	}

	[CompilerGenerated]
	private sealed class 七丞丌丅丌业业与丙
	{
		public 万丐东丗下世丅丗丄 section; //Field offset: 0x10

		public 七丞丌丅丌业业与丙() { }

		internal bool 丝专丂丂丏丝丝丗丄(MainStoreSectionView x) { }

	}

	[CompilerGenerated]
	private sealed class 丕丅丟丙丈丏上三上 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public MainStoreView <>4__this; //Field offset: 0x20

		private override object System.Collections.Generic.IEnumerator<System.Object>.Current
		{
			[DebuggerHidden]
			private get { } //Length: 5
		}

		private override object System.Collections.IEnumerator.Current
		{
			[DebuggerHidden]
			private get { } //Length: 5
		}

		[DebuggerHidden]
		public 丕丅丟丙丈丏上三上(int <>1__state) { }

		private override bool MoveNext() { }

		[DebuggerHidden]
		private override object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

		[DebuggerHidden]
		private override object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private override void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private override void System.IDisposable.Dispose() { }

	}

	[CompilerGenerated]
	private sealed class 丙且丏丙丐丗丌业七
	{
		public string storeType; //Field offset: 0x10

		public 丙且丏丙丐丗丌业七() { }

		internal bool 丐丑丆专丘丒丏万丕(MainStoreTypeSettings x) { }

	}

	[CompilerGenerated]
	private sealed class 丟一丅下不丌丑丆专
	{
		public 万丐东丗下世丅丗丄 sectionToSelect; //Field offset: 0x10
		public MainStoreView <>4__this; //Field offset: 0x18

		public 丟一丅下不丌丑丆专() { }

		internal bool 丁专七上丛不上丌万(东专丂与丒业万下万 x) { }

		internal void 与丗且丆东丈丏下三() { }

	}

	[CompilerGenerated]
	private static Action<String> 丁丛丘丏业丈下丛丛; //Field offset: 0x0
	private const double 专上丁专丌上业世丐; //Field offset: 0x0
	[CompilerGenerated]
	private static Action<String> 丞七丆丂下丁丟下丂; //Field offset: 0x8
	[CompilerGenerated]
	private static Action<丁万丟丒丒丕一丂丝> 丘业丅且业丗万七丑; //Field offset: 0x10
	private static MainStoreView 丛丗丝丌丒专丘丏丂; //Field offset: 0x18
	[CompilerGenerated]
	private static bool <三专丞丑业丒三三七>k__BackingField; //Field offset: 0x20
	[SerializeField]
	private List<MainStoreTypeSettings> storeTypeSettingsList; //Field offset: 0x50
	[SerializeField]
	private UILabel headerLabel; //Field offset: 0x58
	[SerializeField]
	private BannerWindowWithBack _bannerWindow; //Field offset: 0x60
	[SerializeField]
	private GameObject _holder; //Field offset: 0x68
	[SerializeField]
	private MainStoreSectionTab sectionTab; //Field offset: 0x70
	[SerializeField]
	private MiniPoolMonoBehaviour sectionViewPool; //Field offset: 0x78
	[SerializeField]
	private WidgetLayout widgetLayout; //Field offset: 0x80
	[SerializeField]
	private ScrollViewHelper srollViewHelper; //Field offset: 0x88
	[SerializeField]
	private Transform selectSectionPoint; //Field offset: 0x90
	[SerializeField]
	private float scrollDelta; //Field offset: 0x98
	[SerializeField]
	private float tutorialDelta; //Field offset: 0x9C
	[SerializeField]
	private MiniPoolGroup storePromotionPoolGroup; //Field offset: 0xA0
	[SerializeField]
	private MiniPoolGroup storePromotionInfoPoolGroup; //Field offset: 0xA8
	[SerializeField]
	private Transform promotionInfoUIHolder; //Field offset: 0xB0
	[SerializeField]
	private StorePromotionInfoUIAbstract currentPromotionInfoUI; //Field offset: 0xB8
	[SerializeField]
	private List<UIRect> holderPanels; //Field offset: 0xC0
	[SerializeField]
	private PanelAnchor panelAnchor; //Field offset: 0xC8
	[SerializeField]
	private List<UIRect> rectsToUpdate; //Field offset: 0xD0
	[SerializeField]
	private UIWidget lauputWidget; //Field offset: 0xD8
	[SerializeField]
	private List<GameObject> showToNonPaingUsers; //Field offset: 0xE0
	[SerializeField]
	private GuiApplyersGroup guiApplyersGroup; //Field offset: 0xE8
	[SerializeField]
	private float messageTime; //Field offset: 0xF0
	[SerializeField]
	private GameObject purchaseConfirmationHolder; //Field offset: 0xF8
	[SerializeField]
	private LoadingAnimation loadingAnimation; //Field offset: 0x100
	[SerializeField]
	private BankBannersHolder bannersHolder; //Field offset: 0x108
	[SerializeField]
	private GameObject loginMessageHolder; //Field offset: 0x110
	[SerializeField]
	private UILabel loginMessageLabel; //Field offset: 0x118
	[SerializeField]
	private UILabel messageLable; //Field offset: 0x120
	[SerializeField]
	private ItemListFromInventoryUI currencyUI; //Field offset: 0x128
	[SerializeField]
	private TemplateEventInfoHolder templateEventInfoHolder; //Field offset: 0x130
	[CompilerGenerated]
	private string <且丞丒丑丘世丙丂丌>k__BackingField; //Field offset: 0x138
	private readonly Dictionary<String, 万丐东丗下世丅丗丄> 下丄丞与丂丅丕丕丗; //Field offset: 0x140
	private List<东专丂与丒业万下万> 丑专且丟丕丒业丞不; //Field offset: 0x148
	private readonly Dictionary<String, MainStoreSectionView> 与东丂不七三丂丛丂; //Field offset: 0x150
	private MainStoreSectionView 业丏丞专丙丒万丂丅; //Field offset: 0x158
	private Dictionary<String, String> 专丅与丟世上丌丅丛; //Field offset: 0x160
	private readonly List<万丐东丗下世丅丗丄> 丈丈丕与业丟下丆丂; //Field offset: 0x168
	private bool 丟丌丛丆丄丆丆万且; //Field offset: 0x170
	private bool 且丝丂丛不丅丟东下; //Field offset: 0x171
	private Coroutine 且三丒丛丆与不丆上; //Field offset: 0x178
	private bool 丌不丗丘丅丆丙丝下; //Field offset: 0x180
	private bool 且丗上丄丈与丂丘丞; //Field offset: 0x181
	private float 东丗丐丏丁丗下下丘; //Field offset: 0x184
	[SerializeField]
	private UIScrollBar scrollBar; //Field offset: 0x188
	private string 丆且丒丌丏专丛丑丏; //Field offset: 0x190
	private Color 丟丂丛丐丐丏业丕丟; //Field offset: 0x198
	private bool 丘丞丝三上且且七丐; //Field offset: 0x1A8
	private bool 一专丈业东丞业上丆; //Field offset: 0x1A9
	private bool 万丈专丞丌业丝业业; //Field offset: 0x1AA
	[SerializeField]
	private PreviewOfferPackController _previewOfferPackController; //Field offset: 0x1B0
	private 丁万丟丒丒丕一丂丝 不世与丒上丒且丂丘; //Field offset: 0x1B8
	[SerializeField]
	internal float TMP_ScrollToRightDelta; //Field offset: 0x1C0
	private string 丛业丆丁不下一丟丗; //Field offset: 0x1C8

	internal static event Action<String> 丁丛丘丏业丈下丛丛
	{
		[CompilerGenerated]
		internal add { } //Length: 215
		[CompilerGenerated]
		internal remove { } //Length: 215
	}

	internal static event Action<丁万丟丒丒丕一丂丝> 丘业丅且业丗万七丑
	{
		[CompilerGenerated]
		internal add { } //Length: 223
		[CompilerGenerated]
		internal remove { } //Length: 223
	}

	internal static event Action<String> 丞七丆丂下丁丟下丂
	{
		[CompilerGenerated]
		internal add { } //Length: 223
		[CompilerGenerated]
		internal remove { } //Length: 223
	}

	internal static bool 丁不七且丞世一三与
	{
		[CompilerGenerated]
		internal get { } //Length: 55
		[CompilerGenerated]
		private set { } //Length: 60
	}

	internal MainStoreSectionView 丆丐丈上丘丞丁东丏
	{
		internal get { } //Length: 8
	}

	internal float 上东丑且专业丄丆上
	{
		internal get { } //Length: 9
	}

	internal GameObject 下一丂丘丐丞不丌丐
	{
		internal get { } //Length: 5
	}

	internal static MainStoreView 丑一三丏不丞上丅万
	{
		internal get { } //Length: 55
	}

	internal StorePromotionInfoUIAbstract 且世丌丝丅下丒丒丅
	{
		internal get { } //Length: 8
	}

	internal string 业丏丝丈上万丆丟万
	{
		[CompilerGenerated]
		internal get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	private Dictionary<String, String> 东专世丑专一下丏丅
	{
		private get { } //Length: 909
	}

	public MainStoreView() { }

	private void OnEnable() { }

	public void ShowMessage(string 丟东东丟丗丛丝世丐) { }

	public void U_GoToTicketsBank() { }

	private void Update() { }

	private void 一万丁丅下一上丄丌(万丐东丗下世丅丗丄 丁丝丞万与七东下不) { }

	internal void 一三一丄丘丟七丝与(bool 且丄丘专丟上丝丘丕) { }

	internal void 丁丄丟丅世丂丄七丛(BannerWindowType 丞七丑丘丌三丗丐丝, 丛专世丗不世且丛专 丁丟且丙丝丟七丐三 = null) { }

	[CompilerGenerated]
	internal static void 丂一丄业丁丆世丄丟(Action<String> 丞丟丙丅下万丒丙七) { }

	[CompilerGenerated]
	private static void 丂丌专七丘三不丐丂(bool 丞丟丙丅下万丒丙七) { }

	internal MainStoreSectionView 丂丘世东丁七丅且专() { }

	private void 七丅一丌丟丁丝丘一(丁万丟丒丒丕一丂丝 且业丈下丌且丟上丆) { }

	private void 七不东丈丛丛七丛丞(丛专世丗不世且丛专 丕专丅世丅丟丌丘丞) { }

	internal void 七专丕丝丅下一丟丆() { }

	private void 丄丅七上下丛三且且(double 丆丗丘万专丒业丄丈, 万丐东丗下世丅丗丄 专丄丅万业七万下业 = null) { }

	private void 丄丆业丄丄一不一丄() { }

	private void 丄丕丁丑丁不世丑丟() { }

	[CompilerGenerated]
	private void 丄丝丟与丏丑丙丈丛(string 丞丟丙丅下万丒丙七) { }

	private void 丅丆专丒丁一不不丗() { }

	private void 万七丅丌上丗丄丑丆(丁万丟丒丒丕一丂丝 且业丈下丌且丟上丆) { }

	private void 万丅世丐专丄不七世() { }

	private void 万丆丞丁丝丂丘上丄(bool 业丙东丒七丂业世与 = false) { }

	internal float 万丐丂丗一丙七且一() { }

	private void 万丞上丙丁丘丑丕专(string 丘七丂丙丐业且丌专) { }

	internal StorePromotionInfoUIAbstract 丈上与一丙上丑不丅() { }

	[CompilerGenerated]
	internal static void 丈下丂且丞丌丗丅且(Action<丁万丟丒丒丕一丂丝> 丞丟丙丅下万丒丙七) { }

	[CompilerGenerated]
	internal static void 三丅东不丈丄且专业(Action<String> 丞丟丙丅下万丒丙七) { }

	private void 三与与七丂丅丒丘三(丁万丟丒丒丕一丂丝 且业丈下丌且丟上丆) { }

	internal void 上丈丂丅丛不丄丕丙(丁万丟丒丒丕一丂丝 且业丈下丌且丟上丆) { }

	private void 下丛丙丑丌丏业业三() { }

	private void 丌丌丞丐与专丌与丆(丁万丟丒丒丕一丂丝 丙丁丝丛且丄世丑不) { }

	internal static MainStoreView 丌丗丆丌不丑丝世下() { }

	internal void 不丟丒丝三丑丞东万() { }

	private void 丐一丕丛世与丐丛上(万丐东丗下世丅丗丄 丁丝丞万与七东下不) { }

	private void 丐万丅下下丗丒世丝() { }

	internal void 丐上丕万上丆丈丝与(万丐东丗下世丅丗丄 丁丝丞万与七东下不, bool 七且丞丂丁丑丙丝丘, bool 丞丅丏三与三丐丄丕 = false) { }

	internal void 丐上丕万上丆丈丝与(string 丈丝不丁丂丒丛业丅, bool 七且丞丂丁丑丙丝丘) { }

	private void 丐与与丝三丅与世丆(万丐东丗下世丅丗丄 丁丝丞万与七东下不) { }

	[CompilerGenerated]
	internal static void 丐与业丐下世下七丅(Action<String> 丞丟丙丅下万丒丙七) { }

	private void 丐且世万丏世丘一丌(bool 业丙东丒七丂业世与) { }

	private Dictionary<String, String> 丑丝丄与丌丛且一丄() { }

	internal void 丒万下上丕丒三丙专() { }

	private void 丒丑丘丕丈上丙不业(string 不世上丛三丘业世丆) { }

	private void 专丒丞一且丈丏丂丒(StorePromotionInfoUIAbstract 不丝丝丅七三丑丌丞) { }

	internal void 专丞丁东与专不丄丏() { }

	[CompilerGenerated]
	internal static bool 且丕丕丈一下业下丅() { }

	private void 丕丑丞专世丟丁丑丁(万丐东丗下世丅丗丄 丁丝丞万与七东下不, 丛世与丌专丌三且丘 丆且丌丑丐丄丂丝下) { }

	private void 丕丘专七且且丅丞丁(bool 一丕丝且丌业丕不业) { }

	internal void 世丅专与且万丌丗七(下丏丂且且丘丕业丝 丆万丛丌世丐丁世与) { }

	private void 世上丏丂七世丞三丅(string 七丌丝丂丁丁丄丄丌) { }

	[IteratorStateMachine(typeof(丕丅丟丙丈丏上三上))]
	private IEnumerator 世业丕丗一丑七不丏() { }

	private bool 丘丂丕丄丁丏丌业丝() { }

	internal void 丘丈丅丒丛世丞世丅(bool 丞丟丙丅下万丒丙七) { }

	private void 丘丑丈与丘丁丗世丅() { }

	[CompilerGenerated]
	internal string 丙下丑不东且且不丛() { }

	private void 丙丌丕且丁东东丂不(万丐东丗下世丅丗丄 丁丝丞万与七东下不) { }

	[CompilerGenerated]
	internal static void 业丙丆丌丟丏丘丈丕(Action<String> 丞丟丙丅下万丒丙七) { }

	private void 丛丐丟丈丞三丅丒世(string 丘七丂丙丐业且丌专) { }

	[CompilerGenerated]
	private void 丛丙丝丄丝丝且七丏() { }

	private void 东丛丌丕万丐丁三一() { }

	internal void 丝世丑丝不丝且一丏() { }

	private void 丞丅下丐万七丟下丂(bool 丞丟丙丅下万丒丙七) { }

	internal void 丞与丕丙上专不丗丗() { }

	internal GameObject 丞丛三丁万丆丒丑不() { }

	[CompilerGenerated]
	internal static void 丟丙业丗丅且丏且上(Action<丁万丟丒丒丕一丂丝> 丞丟丙丅下万丒丙七) { }

}
