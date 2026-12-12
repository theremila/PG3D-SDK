//Type is in global namespace

public class SquadInviteGUI : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<丕丌丛世丑丟丈一业, String> <>9__18_0; //Field offset: 0x8
		public static Func<丕丌丛世丑丟丈一业, 丆不丞东丏丞丅丄丒> <>9__24_0; //Field offset: 0x10
		public static Func<丕丌丛世丑丟丈一业, 丆不丞东丏丞丅丄丒> <>9__29_0; //Field offset: 0x18

		private static <>c() { }

		public <>c() { }

		internal 丆不丞东丏丞丅丄丒 三专丗不丙丅丝丞丏(丕丌丛世丑丟丈一业 w) { }

		internal 丆不丞东丏丞丅丄丒 与丟世丂丈丒丑丕业(丕丌丛世丑丟丈一业 w) { }

		internal string 丙一丁丒丙七丛丛丝(丕丌丛世丑丟丈一业 m) { }

	}

	[CompilerGenerated]
	private sealed class 下丗世下三丅丌丑丛 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public SquadInviteGUI <>4__this; //Field offset: 0x20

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
		public 下丗世下三丅丌丑丛(int <>1__state) { }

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

	internal enum 不丝三丄丁丅不一万 : int
	{
		InFriendList = 0,
		LocalPlayers = 1,
		InMyClanList = 2,
	}

	internal struct 丕丌丛世丑丟丈一业
	{
		public string 丘丁丟一一专丏下三; //Field offset: 0x0
		public string 上丗一丄三一丂三丐; //Field offset: 0x8
		public string 丛丒且丌丛丂七丌丄; //Field offset: 0x10
		public string 三下丕丒丞与三丗且; //Field offset: 0x18
		public 不丝三丄丁丅不一万 丐丄丈业丆七丆不丕; //Field offset: 0x20
		public int 世丌业丘且万丐丛丗; //Field offset: 0x24
		public Texture2D 万一专丁丙丄东丝丒; //Field offset: 0x28
		public int 丒丒一且且上三七丁; //Field offset: 0x30
		public int 丗不丅丆且丛上丘丕; //Field offset: 0x34
		public 丆不丞东丏丞丅丄丒 上丈丂丒丒丆丑丝东; //Field offset: 0x38
		public int 丐丆业且丛专不三丛; //Field offset: 0x3C

		public 丕丌丛世丑丟丈一业(string 丘丁丟一一专丏下三, 不丝三丄丁丅不一万 丐丄丈业丆七丆不丕) { }

	}

	internal static SquadInviteGUI 上业三三专丝世业世; //Field offset: 0x0
	public ButtonHandler backBtn; //Field offset: 0x20
	private 不丝三丄丁丅不一万 专丁丄丝一丑丘丄丒; //Field offset: 0x28
	public UILabel canPlayWithLvl; //Field offset: 0x30
	public FriendInviteInfoContainer infoItem; //Field offset: 0x38
	public UIToggle friendsTab; //Field offset: 0x40
	public UIToggle clanTab; //Field offset: 0x48
	public UIToggle clanTabSingle; //Field offset: 0x50
	public GameObject twoTabsGO; //Field offset: 0x58
	public GameObject oneTabGOClan; //Field offset: 0x60
	public UIWrapContent friendsWrap; //Field offset: 0x68
	public UIScrollView friendsScroll; //Field offset: 0x70
	private IDisposable 且上丗万丌丞且东丞; //Field offset: 0x78
	public bool isActive; //Field offset: 0x80
	private List<丕丌丛世丑丟丈一业> 丕下丞丄一丟丅丈丑; //Field offset: 0x88

	public SquadInviteGUI() { }

	public void ActivatePanel() { }

	private void Awake() { }

	public void DectivatePanel() { }

	public void OnClansClick() { }

	private void OnDisable() { }

	private void OnEnable() { }

	public void OnFriendsClick() { }

	private void Start() { }

	private int 丄丅一三一丝专丛丁(丕丌丛世丑丟丈一业 不丝七丞丞丛丝丏东, 丕丌丛世丑丟丈一业 万丝丛七三丂丆东丗) { }

	private void 丅丅与上丝一丝专丆() { }

	private void 丆丕丑丒上丅丄丞丈() { }

	private void 丈丅丂一丝丏业丗丏() { }

	private void 丑丌丄丝丟一世丗与() { }

	private void 且丗丘业丄三世三丌() { }

	private void 世丂丞业丝丛且丁不(FriendInviteInfoContainer 丌业东三丑丝业丗三, List<丕丌丛世丑丟丈一业> 与万且丕丙丈世丅专) { }

	private void 丙丞专与丈丞上东丙() { }

	[IteratorStateMachine(typeof(下丗世下三丅丌丑丛))]
	private IEnumerator 丛世丙下一上丁万丛() { }

	private void 东专丅七万丛丕丒丁() { }

	private void 东专丅七万丛丕丒丁(object 丑丝东不且丂七且丞, EventArgs 丝一丒丙丕丄一丙丙) { }

	private void 丝三丗上丌丆丑丌丒() { }

	private void 丞丈不丞一丑丂业万(GameObject 丂丄丝丂业一丝丆丟, int 丌丂丟丁不丕万丆丙, int 与丞丙丟丁丄且丄丕) { }

	private void 丞丌万丆丛上一丐丛() { }

}
