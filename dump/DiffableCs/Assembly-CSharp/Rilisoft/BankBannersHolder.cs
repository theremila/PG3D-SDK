namespace Rilisoft;

internal class BankBannersHolder : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class 专丕丂一一丌丄且与 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public BannerWindowType windowType; //Field offset: 0x20
		public BankBannersHolder <>4__this; //Field offset: 0x28
		public int generation; //Field offset: 0x30
		public Action onFailed; //Field offset: 0x38
		public Func<BannerWindow, Boolean> beforeOpenBanner; //Field offset: 0x40
		public 丛专世丗不世且丛专 bannerParams; //Field offset: 0x48
		public int panelsDepthIncrement; //Field offset: 0x178
		public Action<BannerWindow> onOpened; //Field offset: 0x180
		private string <bannerPath>5__2; //Field offset: 0x188
		private float <deadline>5__3; //Field offset: 0x190
		private IEnumerator<丙丛七丙丛丒且丁且> <request>5__4; //Field offset: 0x198
		private 丙丛七丙丛丒且丁且 <result>5__5; //Field offset: 0x1A0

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
		public 专丕丂一一丌丄且与(int <>1__state) { }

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

	private const float 丗丌丒专七丙丐丘一; //Field offset: 0x0
	private IDisposable 专上业且专丐专一丄; //Field offset: 0x20
	[SerializeField]
	private bool _needHideByOnApplicationPause; //Field offset: 0x28
	[SerializeField]
	private Transform content; //Field offset: 0x30
	private GameObject 世且丟丑丘丕丟丘七; //Field offset: 0x38
	public BankBannersHolderInfluencer influencer; //Field offset: 0x40
	private readonly Dictionary<BannerWindowType, GameObject> 且丈下一丐丝丟丒丕; //Field offset: 0x48
	private readonly Dictionary<BannerWindowType, GameObject> 专丈丌丟不上丞与丘; //Field offset: 0x50
	private int 丝丑一丂丞世丏业下; //Field offset: 0x58
	private int 丐业丏丌丘世七丁丁; //Field offset: 0x5C
	private int 万丆不东下丞丁丟万; //Field offset: 0x60
	private bool 七丌且丑丅丛丕丌七; //Field offset: 0x64

	internal bool 与丑东丛丙丆丏丑世
	{
		internal get { } //Length: 5
		internal set { } //Length: 4
	}

	internal bool 丐业且丝丅丘丄不丁
	{
		internal get { } //Length: 80
	}

	internal bool 丗丈丁丆上七丌一丂
	{
		internal get { } //Length: 15
	}

	public GameObject 丝丄且丝丝一丌不丂
	{
		 get { } //Length: 5
	}

	public BankBannersHolder() { }

	public void ClearBackSubscription() { }

	public GameObject get_CurrentBanner() { }

	private void OnApplicationPause(bool 丐丂上丁丂万且且不) { }

	private void OnDisable() { }

	internal void Reset() { }

	public void ShowBanner(BannerWindowType 丞丅丏世丞丞一丌丄, Func<BannerWindow, Boolean> 丕且丌万丒世丐上丑 = null, 丛专世丗不世且丛专 丕专丅世丅丟丌丘丞 = null, int 上上万丝世万丐丑下 = 0, Action<BannerWindow> 丗丝丁下下东一七下 = null, Action 业丛丙丅丗不丕丞上 = null) { }

	public void U_HideBanner() { }

	private void Update() { }

	private void 一丄丈且丐东不丅专(bool 丅丐丛丛丞丟万丆丕) { }

	[CompilerGenerated]
	private void 一下丌且丅不三丅丂() { }

	internal static bool 丂丂丕丄世丄业丞不(int 丙不丘丘三专东一万, int 一万丏不丗丕丝丗丌) { }

	private GameObject 丅与丈万丞丕丟下不(BannerWindowType 丞丅丏世丞丞一丌丄) { }

	private void 万上丒业不与万一丅() { }

	internal bool 三丑七下且丈丞下且() { }

	private void 不七与丁万丝丏七丝(int 专东东丛丄丗业丈一) { }

	private void 不丒东丘一丒东丏丙(BannerWindowType 丞丅丏世丞丞一丌丄, GameObject 丄业丑业丂丕下丈与, GameObject 上业三三专丝世业世) { }

	[IteratorStateMachine(typeof(专丕丂一一丌丄且与))]
	private IEnumerator 不丕丄上一丟丁丛与(BannerWindowType 丞丅丏世丞丞一丌丄, int 专东东丛丄丗业丈一, Func<BannerWindow, Boolean> 丕且丌万丒世丐上丑, 丛专世丗不世且丛专 丕专丅世丅丟丌丘丞, int 上上万丝世万丐丑下, Action<BannerWindow> 丗丝丁下下东一七下, Action 业丛丙丅丗不丕丞上) { }

	internal void 与丞丐丑下一丘万丑(bool 丞丟丙丅下万丒丙七) { }

	private GameObject 丏一丒丂丄丄万丛丏(BannerWindowType 丞丅丏世丞丞一丌丄) { }

	internal static bool 丑丈丈丈丈不丆丝东(bool 与世丁不丒丁丁丒丝, GameObject 丄业丑业丂丕下丈与) { }

	private void 专丅丕且不东万三丈(int 专东东丛丄丗业丈一) { }

	internal bool 丘上东丛东丑且丈世() { }

	private void 丘且万丛丅三不丐业(GameObject 七丄三专丙丘七且与, BannerWindowType 丞丅丏世丞丞一丌丄, Func<BannerWindow, Boolean> 丕且丌万丒世丐上丑, 丛专世丗不世且丛专 丕专丅世丅丟丌丘丞, int 上上万丝世万丐丑下, Action<BannerWindow> 丗丝丁下下东一七下 = null, Action 业丛丙丅丗不丕丞上 = null) { }

	private static string 丘丟七丟三丈丝且丌(BannerWindowType 丞丅丏世丞丞一丌丄) { }

	private void 业丈丕丆上丙东丑下() { }

	internal bool 东与东下万丕丕丄万() { }

}
