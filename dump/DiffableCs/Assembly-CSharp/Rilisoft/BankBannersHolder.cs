namespace Rilisoft;

internal class BankBannersHolder : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class 业丏且丏七丞东一三 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public BannerWindowType windowType; //Field offset: 0x20
		public BankBannersHolder <>4__this; //Field offset: 0x28
		public int generation; //Field offset: 0x30
		public Action onFailed; //Field offset: 0x38
		public Func<BannerWindow, Boolean> beforeOpenBanner; //Field offset: 0x40
		public 丕丅丅丒丒万丗丏丅 bannerParams; //Field offset: 0x48
		public int panelsDepthIncrement; //Field offset: 0x178
		public Action<BannerWindow> onOpened; //Field offset: 0x180
		private string <bannerPath>5__2; //Field offset: 0x188
		private float <deadline>5__3; //Field offset: 0x190
		private IEnumerator<专丒丂丝业丅丐丝丟> <request>5__4; //Field offset: 0x198
		private 专丒丂丝业丅丐丝丟 <result>5__5; //Field offset: 0x1A0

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
		public 业丏且丏七丞东一三(int <>1__state) { }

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

	private const float 世与一丏专业世丐一; //Field offset: 0x0
	private IDisposable 世丅丘丁丗三丗丄丗; //Field offset: 0x20
	[SerializeField]
	private bool _needHideByOnApplicationPause; //Field offset: 0x28
	[SerializeField]
	private Transform content; //Field offset: 0x30
	private GameObject 三与丟七丁丝丘丌丝; //Field offset: 0x38
	public BankBannersHolderInfluencer influencer; //Field offset: 0x40
	private readonly Dictionary<BannerWindowType, GameObject> 丗下丟丐丞不丞万丘; //Field offset: 0x48
	private readonly Dictionary<BannerWindowType, GameObject> 丐丗不丆下且一七下; //Field offset: 0x50
	private int 丗丘丘丞丁一且不丁; //Field offset: 0x58
	private int 丐世与上三万七丁丙; //Field offset: 0x5C
	private int 东丐丌丙世万丟丄丐; //Field offset: 0x60
	private bool 丁丐东丗丗东丕丛丙; //Field offset: 0x64

	internal bool 丂丙丅丛丄丂丞丅世
	{
		internal get { } //Length: 80
	}

	public GameObject 不丘丞东丘丈丑丝与
	{
		 get { } //Length: 5
	}

	internal bool 丙丂丆丅丒世丛且万
	{
		internal get { } //Length: 5
		internal set { } //Length: 4
	}

	internal bool 丝丌与丈丞一丙丁丞
	{
		internal get { } //Length: 15
	}

	public BankBannersHolder() { }

	public void ClearBackSubscription() { }

	public GameObject get_CurrentBanner() { }

	private void OnApplicationPause(bool 且丞且丄丂东一且丏) { }

	private void OnDisable() { }

	internal void Reset() { }

	public void ShowBanner(BannerWindowType 丙七丘丛丄专丙世三, Func<BannerWindow, Boolean> 丗万丗东丕丐丘三丕 = null, 丕丅丅丒丒万丗丏丅 丕丄丅专丑下丙丙丁 = null, int 东丝丆丆三上上东丟 = 0, Action<BannerWindow> 丝丟丙下丗专上丘丕 = null, Action 丐业丙丐万与且丘丁 = null) { }

	public void U_HideBanner() { }

	private void Update() { }

	[IteratorStateMachine(typeof(业丏且丏七丞东一三))]
	private IEnumerator 一专专世丄下丛丆丁(BannerWindowType 丙七丘丛丄专丙世三, int 下丛一且与丆丒丏丂, Func<BannerWindow, Boolean> 丗万丗东丕丐丘三丕, 丕丅丅丒丒万丗丏丅 丕丄丅专丑下丙丙丁, int 东丝丆丆三上上东丟, Action<BannerWindow> 丝丟丙下丗专上丘丕, Action 丐业丙丐万与且丘丁) { }

	internal bool 一丘丈丏下丁一丄丞() { }

	private static string 丄丗丄万与丄丒丑丐(BannerWindowType 丙七丘丛丄专丙世三) { }

	private void 万丘丌丟不丛丛丑丂(bool 东丂下丁丕丆丄一丒) { }

	private void 丈与专丒七丂东丅且() { }

	private void 三丌且丌东不下丄七(int 下丛一且与丆丒丏丂) { }

	internal static bool 上丁业丄丁丁专丝丈(bool 丄丄万不丏丁下丒丌, GameObject 丐丗丟丌丌丘丐丅丄) { }

	private void 上与东丂丞丐丞丄上(BannerWindowType 丙七丘丛丄专丙世三, GameObject 丐丗丟丌丌丘丐丅丄, GameObject 下万丝丛业丁一丕丁) { }

	private void 下且三世丑与三丏丈() { }

	private void 丑七丂一且丗丞与丗(int 下丛一且与丆丒丏丂) { }

	private GameObject 且七一丕丟丂丂丝七(BannerWindowType 丙七丘丛丄专丙世三) { }

	internal bool 丘丕东万丑上丞上丘() { }

	internal static bool 业丈丒丏丝丄丙丂七(int 丝上且业丄丈专与业, int 上上丅丈下丌丟上丞) { }

	private void 业丏一上丆丑丗万业(GameObject 丌丅万万与专丌丝丗, BannerWindowType 丙七丘丛丄专丙世三, Func<BannerWindow, Boolean> 丗万丗东丕丐丘三丕, 丕丅丅丒丒万丗丏丅 丕丄丅专丑下丙丙丁, int 东丝丆丆三上上东丟, Action<BannerWindow> 丝丟丙下丗专上丘丕 = null, Action 丐业丙丐万与且丘丁 = null) { }

	private GameObject 业丙丁丁世丗上丛万(BannerWindowType 丙七丘丛丄专丙世三) { }

	[CompilerGenerated]
	private void 丛丘丈丕丁七三丕丁() { }

	internal void 丞丐万丁丕七丏下业(bool 丞丟丟上七丗不下丐) { }

	internal bool 丟丁丈专丟丒丏丝丁() { }

}
