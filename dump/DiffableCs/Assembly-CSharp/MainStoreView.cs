//Type is in global namespace

internal sealed class MainStoreView : PGBehaviour
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<丝丑与丆一丗丒不丑, Boolean> <>9__81_0; //Field offset: 0x8
		public static Func<丟丛一丂万一一世上, Boolean> <>9__81_1; //Field offset: 0x10
		public static Func<丟丛一丂万一一世上, Boolean> <>9__81_2; //Field offset: 0x18

		private static <>c() { }

		public <>c() { }

		internal bool 丈不不三丕万一业万(丟丛一丂万一一世上 x) { }

		internal bool 下丒丑丈丙丟丂且丒(丟丛一丂万一一世上 value) { }

		internal bool 丗丆丏丁且且一丗丁(丝丑与丆一丗丒不丑 sec) { }

	}

	public class MainStoreTypeSettings
	{
		public string type; //Field offset: 0x10
		public List<GameObject> objectsToEnable; //Field offset: 0x18
		public string headerKey; //Field offset: 0x20

		public MainStoreTypeSettings() { }

	}

	[CompilerGenerated]
	private sealed class 丈与丂丌丏七丞丏丗
	{
		public string storeType; //Field offset: 0x10

		public 丈与丂丌丏七丞丏丗() { }

		internal bool 三专丁丆丗丌业三丂(MainStoreTypeSettings x) { }

	}

	[CompilerGenerated]
	private sealed class 丘丙丄丂世丕丝丑丅
	{
		public 丝丑与丆一丗丒不丑 sectionToSelect; //Field offset: 0x10
		public MainStoreView <>4__this; //Field offset: 0x18

		public 丘丙丄丂世丕丝丑丅() { }

		internal void 一丂丐丝业丛业丄丁() { }

		internal bool 世丐丘一七一丌丛丟(丏东丅丟且一丛丛丒 x) { }

	}

	[CompilerGenerated]
	private sealed class 丙丂丁上丐七丑丅一 : IEnumerator<Object>, IEnumerator, IDisposable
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
		public 丙丂丁上丐七丑丅一(int <>1__state) { }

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
	private sealed class 业与万丘丘业丞专丘
	{
		public 丝丑与丆一丗丒不丑 section; //Field offset: 0x10

		public 业与万丘丘业丞专丘() { }

		internal bool 业上且丙丘丄东丝丕(MainStoreSectionView x) { }

	}

	[CompilerGenerated]
	private sealed class 丛丘丝七丟丂丕丈丘
	{
		public 丝丑与丆一丗丒不丑 section; //Field offset: 0x10

		public 丛丘丝七丟丂丕丈丘() { }

		internal bool 丄东丙丘东丆业丐丏(MainStoreSectionView x) { }

	}

	[CompilerGenerated]
	private static Action<String> 且丂丘丆丒丗万万丒; //Field offset: 0x0
	private const double 丈丄丐且丘丄丗上丁; //Field offset: 0x0
	[CompilerGenerated]
	private static Action<String> 世丙不专丙业丙上丁; //Field offset: 0x8
	[CompilerGenerated]
	private static Action<丌与丁丆丞丂下一丙> 下与丟业丂丑丒万丅; //Field offset: 0x10
	private static MainStoreView 丑丝丈下下下丁丗丒; //Field offset: 0x18
	[CompilerGenerated]
	private static bool <不万丝丑七丏丘与丏>k__BackingField; //Field offset: 0x20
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
	private string <丂东丐丒东丑丐七丄>k__BackingField; //Field offset: 0x138
	private readonly Dictionary<String, 丝丑与丆一丗丒不丑> 丑丝丁专丝丐与不业; //Field offset: 0x140
	private List<丏东丅丟且一丛丛丒> 丝丅丒丟丑且不丛丕; //Field offset: 0x148
	private readonly Dictionary<String, MainStoreSectionView> 丟丝且且且一丆丛三; //Field offset: 0x150
	private MainStoreSectionView 丅丅不一丌与下丕上; //Field offset: 0x158
	private Dictionary<String, String> 丛丕业丄丏丆丝丙丐; //Field offset: 0x160
	private readonly List<丝丑与丆一丗丒不丑> 丝一丑万且东丁丆丏; //Field offset: 0x168
	private bool 丂七与丕三丄丆专不; //Field offset: 0x170
	private bool 丌丝丐丝一七丑丁且; //Field offset: 0x171
	private Coroutine 丙世业丛丘丂丆丞丂; //Field offset: 0x178
	private bool 东丙丝丛丄丌上东丌; //Field offset: 0x180
	private bool 不丛丟一丄丐上丁丌; //Field offset: 0x181
	private float 丐丗丒丟丌丒丕丘丕; //Field offset: 0x184
	[SerializeField]
	private UIScrollBar scrollBar; //Field offset: 0x188
	private string 丈丙业丙世丄丐下下; //Field offset: 0x190
	private Color 丌下万万丒上丅上丛; //Field offset: 0x198
	private bool 与不七与丅丁丘业与; //Field offset: 0x1A8
	private bool 一东丌与与丟丁七丟; //Field offset: 0x1A9
	private bool 丆三丝丒丈七一与丙; //Field offset: 0x1AA
	[SerializeField]
	private PreviewOfferPackController _previewOfferPackController; //Field offset: 0x1B0
	private 丌与丁丆丞丂下一丙 与三七丆万与丕与七; //Field offset: 0x1B8
	[SerializeField]
	internal float TMP_ScrollToRightDelta; //Field offset: 0x1C0
	private string 上一丙丗上丐丆万一; //Field offset: 0x1C8

	internal static event Action<丌与丁丆丞丂下一丙> 下与丟业丂丑丒万丅
	{
		[CompilerGenerated]
		internal add { } //Length: 223
		[CompilerGenerated]
		internal remove { } //Length: 223
	}

	internal static event Action<String> 且丂丘丆丒丗万万丒
	{
		[CompilerGenerated]
		internal add { } //Length: 215
		[CompilerGenerated]
		internal remove { } //Length: 215
	}

	internal static event Action<String> 世丙不专丙业丙上丁
	{
		[CompilerGenerated]
		internal add { } //Length: 223
		[CompilerGenerated]
		internal remove { } //Length: 223
	}

	internal MainStoreSectionView 万丈三专丆丘丂丒丐
	{
		internal get { } //Length: 8
	}

	internal static bool 万世业下丑世下业东
	{
		[CompilerGenerated]
		internal get { } //Length: 55
		[CompilerGenerated]
		private set { } //Length: 60
	}

	internal GameObject 万丘东丙七上丝一丘
	{
		internal get { } //Length: 5
	}

	internal string 上丛专丗与一世丁且
	{
		[CompilerGenerated]
		internal get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	private Dictionary<String, String> 丏丈丛丌丁丌丆丘七
	{
		private get { } //Length: 909
	}

	internal static MainStoreView 丒丘丆丒丟丕万东东
	{
		internal get { } //Length: 55
	}

	internal StorePromotionInfoUIAbstract 且下丑丙丒世与丐丁
	{
		internal get { } //Length: 8
	}

	internal float 丟丙丐丝不世丂丑丅
	{
		internal get { } //Length: 9
	}

	public MainStoreView() { }

	private void OnEnable() { }

	public void ShowMessage(string 七丗不下丒七七业丐) { }

	public void U_GoToTicketsBank() { }

	private void Update() { }

	[CompilerGenerated]
	private static void 丁与丕丑上万一丗丌(bool 丞丟丟上七丗不下丐) { }

	internal void 丁丗丘丛三且丁丟丅(丝丑与丆一丗丒不丑 丄三三丛丗丐世三丌, bool 万丑丘丂与丄丝丐丛, bool 与丗万丆丒丈丗丕上 = false) { }

	internal void 丁丗丘丛三且丁丟丅(string 丂丟丙丆丗业丈业丂, bool 万丑丘丂与丄丝丐丛) { }

	private void 丁丙一丄丙一丟万三() { }

	[CompilerGenerated]
	internal static void 丂上专丒三三东丗丅(Action<String> 丞丟丟上七丗不下丐) { }

	private void 七丆万专丙一丞丌丏() { }

	[CompilerGenerated]
	internal static void 七三丂丆丟丙丏丘世(Action<丌与丁丆丞丂下一丙> 丞丟丟上七丗不下丐) { }

	[CompilerGenerated]
	private void 七业一专丗丝丕世丏(string 丞丟丟上七丗不下丐) { }

	internal void 丄一下丙丆丂专丛丕() { }

	private void 丄三不丟丟七丏业一(丌与丁丆丞丂下一丙 丟丈丝丞与丏丕丞丕) { }

	[CompilerGenerated]
	internal string 丄世丂丌丘丐丆丄不() { }

	internal void 丆不丁专丟丆丄七不() { }

	private void 万丞丙丈丞丆丒三上() { }

	private void 丈丞丂丈丟丛丛丁丂() { }

	internal MainStoreSectionView 三丟丂丑丌专丗三丄() { }

	private Dictionary<String, String> 上丛不与三上丛丟万() { }

	[CompilerGenerated]
	internal static void 上东丌丗专万专且丏(Action<String> 丞丟丟上七丗不下丐) { }

	private void 丌万丛万下丄世世丄(string 业不丙上万丕三东丅) { }

	internal void 丌丈七丁七不丟上上() { }

	private void 丌丞丒丘东七丘三下(bool 丞丟丟上七丗不下丐) { }

	private void 丌丟丐下且与且丆下(丝丑与丆一丗丒不丑 丄三三丛丗丐世三丌) { }

	private void 丌丟丛专丙七三丁且() { }

	internal void 不丅三丘一不丏丏不(BannerWindowType 丅与不与世丛丝丅丒, 丕丅丅丒丒万丗丏丅 丏世三世七且丟下丁 = null) { }

	private void 不丑丞丟丅东丘与丝(丕丅丅丒丒万丗丏丅 丕丄丅专丑下丙丙丁) { }

	private void 丏丆不丛丗东丌一丑() { }

	internal float 丐一万丘万丒下丏丛() { }

	internal void 丐丄一东丄丕与下七() { }

	[CompilerGenerated]
	internal static bool 丐丕且丞丅与丄上万() { }

	private void 丑一丗一丒丅万丄丕(丝丑与丆一丗丒不丑 丄三三丛丗丐世三丌, 三丙东丛丐丁世丒万 且丙丅上下丁业丐丅) { }

	internal static MainStoreView 丑下与丕一丈丅丁丛() { }

	internal void 丑丌与东丌与万丕丛(bool 丞丟丟上七丗不下丐) { }

	private void 丒丂专丁丕丏七丙丗(丌与丁丆丞丂下一丙 丟丈丝丞与丏丕丞丕) { }

	[CompilerGenerated]
	internal static void 专与七丘专丘世丈东(Action<丌与丁丆丞丂下一丙> 丞丟丟上七丗不下丐) { }

	private bool 专丗丄一丑丝三丁七() { }

	private void 专世业丈丟丝丐丆丛(bool 丄万丛丞丏业丅丕不 = false) { }

	internal void 专业专上万世丏丂丘() { }

	internal void 专丛与丝七东丛不一() { }

	private void 丗丆业丒丝丛丅丁丑(string 不丁世丈丐三丑丆丞) { }

	private void 且丏东下一丅丌专丏() { }

	[CompilerGenerated]
	private void 丕丘且丂七丂且丄丞() { }

	private void 丕丞一丟丛丝万万丈(double 丛丞丝丑下下丞丞与, 丝丑与丆一丗丒不丑 三世丄三不丘且丌上 = null) { }

	private void 世丆丌上三丗丘丌丐(string 丅丞三丂丆三专万东) { }

	private void 丘丗东世世下丘不不(丌与丁丆丞丂下一丙 丟丈丝丞与丏丕丞丕) { }

	private void 丘丕且丗一上丛三世(StorePromotionInfoUIAbstract 丞丄丆丄丟丕不上世) { }

	internal void 丙一丈丞上万丑业丝(东丌丘一且不世丘专 且丟丁东丒丘丆丟且) { }

	private void 业丁丞上丅丕专三丄(bool 丄万丛丞丏业丅丕不) { }

	internal void 丛丕丏下七丈不丑万(丌与丁丆丞丂下一丙 丟丈丝丞与丏丕丞丕) { }

	private void 丛丟万丌丁丝丏且丝(string 丅丞三丂丆三专万东) { }

	[CompilerGenerated]
	internal static void 东丂东东三丂丒丟丑(Action<String> 丞丟丟上七丗不下丐) { }

	private void 东与丌丘丗丙丁丙丈() { }

	internal void 东丐丁丘万丒与三与(bool 东丐七专下下丅丂丂) { }

	private void 丝七丟丄丕丗业丂丅(bool 下丛万丄丈一丗丘丕) { }

	internal StorePromotionInfoUIAbstract 丝上丟与专丏丐且丅() { }

	internal GameObject 丞丁丘丛东下三丞且() { }

	private void 丞七丗丑丆万专丈丌(丝丑与丆一丗丒不丑 丄三三丛丗丐世三丌) { }

	[CompilerGenerated]
	internal static void 丞丄东丈丁丆丑丆且(Action<String> 丞丟丟上七丗不下丐) { }

	private void 丞丐丒丟丂丄上丞丈(丝丑与丆一丗丒不丑 丄三三丛丗丐世三丌) { }

	[IteratorStateMachine(typeof(丙丂丁上丐七丑丅一))]
	private IEnumerator 丟一三丈上专世七丝() { }

	private void 丟丈世丝专不丅丒丌(丝丑与丆一丗丒不丑 丄三三丛丗丐世三丌) { }

	private void 丟丕丗丟丞丄丐丗与(丌与丁丆丞丂下一丙 三丏丌丁上丟且丁丈) { }

}
