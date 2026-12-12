//Type is in global namespace

public sealed class ExpController : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Action<String> <>9__55_1; //Field offset: 0x8
		public static Action<String> <>9__55_0; //Field offset: 0x10
		public static Action<String> <>9__60_0; //Field offset: 0x18
		public static Action<String> <>9__60_1; //Field offset: 0x20

		private static <>c() { }

		public <>c() { }

		internal void 一东七且业丆业丗丑(string x) { }

		internal void 上七丕不丒三丕世丞(string x) { }

		internal void 丌丏不丄东丁且万三(string x) { }

		internal void 丞丅丕七丈丘丂下丐(string x) { }

	}

	[CompilerGenerated]
	private sealed class 一丙丟丈丄丟丁业丄 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public ExpController <>4__this; //Field offset: 0x20
		public bool showLevelUpPanel; //Field offset: 0x28
		public int newRank; //Field offset: 0x2C
		public AudioClip sound; //Field offset: 0x30
		private int <tier>5__2; //Field offset: 0x38
		private bool <isTierLevelup>5__3; //Field offset: 0x3C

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
		public 一丙丟丈丄丟丁业丄(int <>1__state) { }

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
	private sealed class 丄丁丕丞丆丆丞东丏 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public string itemTag; //Field offset: 0x20
		public CategoryNames category; //Field offset: 0x28
		public GameObject tierPanel; //Field offset: 0x30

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
		public 丄丁丕丞丆丆丞东丏(int <>1__state) { }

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
	private sealed class 丕丆丂三七丛丐丆丛 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public GameObject tierPanel; //Field offset: 0x20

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
		public 丕丆丂三七丛丐丆丛(int <>1__state) { }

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
	private static Action<一东丌丆丆一上万丄> 丕丟一丟七不丗丑一; //Field offset: 0x0
	public const int MaxLobbyLevel; //Field offset: 0x0
	[CompilerGenerated]
	private static Action 且丂七丒丌与丐业丆; //Field offset: 0x8
	[CompilerGenerated]
	private static Action 丑业不丏丘三丛且丈; //Field offset: 0x10
	public static readonly Int32[] LevelsForTiers; //Field offset: 0x18
	private static ExpController 丛丗丝丌丒专丘丏丂; //Field offset: 0x20
	[SerializeField]
	internal BankBannersHolder bannersHolder; //Field offset: 0x20
	[SerializeField]
	private ExpView _experienceView; //Field offset: 0x28
	[SerializeField]
	private RankIndicatorGuiElement _rankIndicator; //Field offset: 0x30
	[SerializeField]
	private GameObject _expProgressContainer; //Field offset: 0x38
	[SerializeField]
	private GameObject _raitingProgressContainer; //Field offset: 0x40
	[CompilerGenerated]
	private bool <东丆三丙丟丈丕专七>k__BackingField; //Field offset: 0x48
	private bool 丌丆丙不不丈一专三; //Field offset: 0x49
	[CompilerGenerated]
	private bool <丙丞世专一丐上丑丑>k__BackingField; //Field offset: 0x4A
	internal bool 丞丕且东专下丙东丏; //Field offset: 0x4B
	private bool 丝三丂丛世丑丝且丅; //Field offset: 0x4C

	internal static event Action 丑业不丏丘三丛且丈
	{
		[CompilerGenerated]
		internal add { } //Length: 242
		[CompilerGenerated]
		internal remove { } //Length: 242
	}

	internal static event Action 且丂七丒丌与丐业丆
	{
		[CompilerGenerated]
		internal add { } //Length: 242
		[CompilerGenerated]
		internal remove { } //Length: 242
	}

	internal static event Action<一东丌丆丆一上万丄> 丕丟一丟七不丗丑一
	{
		[CompilerGenerated]
		internal add { } //Length: 257
		[CompilerGenerated]
		internal remove { } //Length: 257
	}

	internal Camera 丁丗与业丆丄上丕与
	{
		internal get { } //Length: 125
	}

	internal bool 三丝专丐丌下丂下丌
	{
		internal get { } //Length: 134
		internal set { } //Length: 205
	}

	internal bool 上丏专不丄丕丏丒七
	{
		[CompilerGenerated]
		internal get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 4
	}

	internal int 下与上丌三丌七丐丕
	{
		internal get { } //Length: 90
	}

	internal int 不丗丑丐且丈丄上一
	{
		internal get { } //Length: 214
	}

	internal bool 丐丏丟丞东一丝丏丅
	{
		internal get { } //Length: 55
	}

	internal static ExpController 丑一三丏不丞上丅万
	{
		internal get { } //Length: 79
	}

	internal bool 丑丐三丏与丌丈业世
	{
		[CompilerGenerated]
		internal get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 4
	}

	internal static int 丗丕丘丄东丂丄丘七
	{
		internal get { } //Length: 6
	}

	internal bool 丙丌丟丑不与丁上丐
	{
		internal get { } //Length: 202
		internal set { } //Length: 8
	}

	private static ExpController() { }

	public ExpController() { }

	private void Awake() { }

	public void HandleContinueButton(GameObject 丌七丙丅丐专丐丛下) { }

	public void HandleNewAvailableItem(GameObject 丌七丙丅丐专丐丛下, NewAvailableItemInShop 丌丑且丝世下丄七世) { }

	public void HandleShopButtonFromTierPanel(GameObject 丌七丙丅丐专丐丛下) { }

	private void OnDestroy() { }

	private void OnDisable() { }

	private void OnEnable() { }

	private void Start() { }

	private void Update() { }

	private void 一丝万下丛丛丘丕世(int 下专丟丘下丏专三专, int 丂丌丏与丛七三丁丙, int 丟万三且与丕丈丗丑, AudioClip 业丐丑七丙上丁三丁, AudioClip 丟三丄丞丐丈丄业丟, AudioClip 专丂东三世万丂丆丛 = null) { }

	[CompilerGenerated]
	internal static void 丁丐丕上丅丟与丄丛(Action<一东丌丆丆一上万丄> 丞丟丙丅下万丒丙七) { }

	internal bool 丁业业东丌丄东东丌(Camera 不丆上东丆东丘丆丒) { }

	[CompilerGenerated]
	internal static void 丂东与东丒丅不丆万(Action 丞丟丙丅下万丒丙七) { }

	internal static string 丄丂不上丕丞丑丟丄(int 东专丕下丕七七且丏, int 丟丒三七一丁丗丕丐) { }

	internal static int 丄不丟三世丁不丑丅() { }

	internal void 丅世东三丐丏丐丕万(bool 丞丟丙丅下万丒丙七) { }

	private void 丆丌丗下下丑丕不一(Scene 丐东丕且东丑万丑丆, LoadSceneMode 丗东万丌业东丞丌丌) { }

	private static void 丆丏丄且东且万且丑(int 下专丟丘下丏专三专, int 丂丌丏与丛七三丁丙, int 丙丂万丌丑丌丞丂丙) { }

	internal static FilterMaps 万上丑丘丝丗专丁丂() { }

	private string 万丒东丐三一七一丟(string 丂丙丕东专丒不业七) { }

	internal static void 丈丆一丅丟丝下丐丈(GameObject 丌七丙丅丐专丐丛下) { }

	internal Camera 三丏丌丁丕丟丘丏丏() { }

	internal bool 上丘下不丁上丒丐三() { }

	internal static bool 下丝专丛丒丆丟且业(int 丑万专丟专东不业丈, out int 丟丑上不丂下万丐万, out int 丅丙不丗丑丐丁丄丅) { }

	internal static int 丌三专上丙丑丗世丟(int 丄丙丈丒上一丕丈东) { }

	internal static string 丌上与丐东丂丁丁丑() { }

	internal static ExpController 丌丗丆丌不丑丝世下() { }

	internal static float 不丅丌丐与丑丗一丛() { }

	[CompilerGenerated]
	internal static void 与丑一丞不丄东下丟(Action 丞丟丙丅下万丒丙七) { }

	[IteratorStateMachine(typeof(丕丆丂三七丛丐丆丛))]
	private IEnumerator 与丛七丆丌丟丗丑业(GameObject 丌七丙丅丐专丐丛下) { }

	[CompilerGenerated]
	internal bool 丏七丈丅丟丗一丌丅() { }

	internal int 丏丅丑丝且丆丂不丑() { }

	internal static float 丏且丒三且丅专丕丈(int 丒万丛专丙东丆丏丂) { }

	private static string 丐丒丂丟上丅与业丑(int 丝下丏丕丆丂万丑上) { }

	[IteratorStateMachine(typeof(一丙丟丈丄丟丁业丄))]
	private IEnumerator 丐丘丐丝万丅世七丏(int 不丕一丑专丂丌丒三, int 丌丄丒丝丅丟丒与丝, int 丑且与丄丄三七丑丐, bool 丘丝不丒专丒专三丂, AudioClip 上与业丁丘丗丌丑上) { }

	internal bool 丒丁丄丄一丄丙丂丙() { }

	internal static int 丒世东三丝与下丅丑() { }

	[CompilerGenerated]
	internal static void 专且且丟万丌丝丐丟(Action 丞丟丙丅下万丒丙七) { }

	[CompilerGenerated]
	private void 丗丑三丗丝七万丑且(bool 丞丟丙丅下万丒丙七) { }

	[CompilerGenerated]
	internal bool 丘万丏业丛一丟丕丐() { }

	[CompilerGenerated]
	private void 丘丏丛世丒丄丕业丒(bool 丞丟丙丅下万丒丙七) { }

	private void 丘丗丌丝丄丑丙丒一(一东丌丆丆一上万丄 丈丞上万丈丁东专丐) { }

	internal void 丘丘丆万丁丝丝丐且(bool 丞丟丙丅下万丒丙七) { }

	[CompilerGenerated]
	internal static void 丙丅且专专丞与世丅(Action 丞丟丙丅下万丒丙七) { }

	internal bool 丙丑丏丐与丐丞与丟() { }

	internal int 丙丕丁与丄丆世专业() { }

	private void 业丛丌东丞丏万专一(bool 丞丟丙丅下万丒丙七) { }

	[IteratorStateMachine(typeof(丄丁丕丞丆丆丞东丏))]
	private IEnumerator 丛上丘上与七不世丞(GameObject 丌七丙丅丐专丐丛下, string 丙不业世丁丝丒丟下, CategoryNames 丗一专丁不丘下丞东) { }

	internal static void 东丟丕一丝与丁丐丙(GameObject 丌七丙丅丐专丐丛下) { }

	internal static int 丟丏与丕丝丐丛七七() { }

	[CompilerGenerated]
	private void 丟丘不丏上丌万丘万(上丕丞丒丄丈专专丏 世丈丁专三专七且丈) { }

	[CompilerGenerated]
	internal static void 丟丝世丘且丙丄丄一(Action<一东丌丆丆一上万丄> 丞丟丙丅下万丒丙七) { }

}
