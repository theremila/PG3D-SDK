namespace Rilisoft;

[DisallowMultipleComponent]
internal class LeaderboardsMiniGameController : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<LeaderboardsMiniGameDataRow, Int32> <>9__20_1; //Field offset: 0x8
		public static Func<LeaderboardsMiniGameDataRow, Int32> <>9__20_2; //Field offset: 0x10
		public static Func<LeaderboardsMiniGameDataRow, Boolean> <>9__20_3; //Field offset: 0x18
		public static Action<Boolean> <>9__22_0; //Field offset: 0x20

		private static <>c() { }

		public <>c() { }

		internal int 上七丑万丈上丒丙丅(LeaderboardsMiniGameDataRow d) { }

		internal void 上下丅东丐丙丘丌丆(bool b) { }

		internal bool 业专丒与丄丛丌下与(LeaderboardsMiniGameDataRow i) { }

		internal int 丞东丕与丟万东不业(LeaderboardsMiniGameDataRow d) { }

	}

	[CompilerGenerated]
	private sealed class 丏丐世下丄业丄且丙 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public LeaderboardsMiniGameController <>4__this; //Field offset: 0x20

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
		public 丏丐世下丄业丄且丙(int <>1__state) { }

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
	private sealed class 丟丈丐七丈丁丈丛丅
	{
		public int playerId; //Field offset: 0x10

		public 丟丈丐七丈丁丈丛丅() { }

		internal bool 七丙丑丑丛丘丏专丆(LeaderboardsMiniGameDataRow r) { }

	}

	private Nullable<与丁东一丛丕不丄丞> 上业专丌世东丅丝业; //Field offset: 0x20
	private Nullable<丐丝丂丄业下丗丂丆> 丁丙丕丏丂丘丑上丕; //Field offset: 0x28
	private bool 丑上丗上丈下丘业一; //Field offset: 0x30
	private int 与丒丘上丝且丌丙丗; //Field offset: 0x34
	private bool 一丆下丕一七丐丛且; //Field offset: 0x38
	private List<LeaderboardsMiniGameDataRow> 丛丐丐业丝丑丘丌丆; //Field offset: 0x40
	[SerializeField]
	private UIButton _friendsButton; //Field offset: 0x48
	[SerializeField]
	private UIButton _topButton; //Field offset: 0x50
	[SerializeField]
	private UIScrollView _scrollView; //Field offset: 0x58
	[SerializeField]
	private BetterWrapContent _betterWrapContent; //Field offset: 0x60
	[SerializeField]
	private LeaderboardsMiniGameCell _baseCell; //Field offset: 0x68

	internal Nullable<与丁东一丛丕不丄丞> 丕世丁丒丙丟且丆丏
	{
		internal get { } //Length: 5
		internal set { } //Length: 165
	}

	private UIScrollManager 世且丝丂丕丒丁丆一
	{
		private get { } //Length: 114
	}

	internal Nullable<丐丝丂丄业下丗丂丆> 丞丛丂业丆丄丆且专
	{
		internal get { } //Length: 5
		internal set { } //Length: 322
	}

	public LeaderboardsMiniGameController() { }

	private void Awake() { }

	private void LateUpdate() { }

	private void OnDestroy() { }

	public void U_ShowFriends() { }

	public void U_ShowTop() { }

	public void UpdateView() { }

	private void 丁丁万丕丞丁丑丅丐(GameObject 不三丗丞下万丛丕丟, int 丏下与丆七丄丛丂丏) { }

	[IteratorStateMachine(typeof(丏丐世下丄业丄且丙))]
	private IEnumerator 七上丄丈丌丄丘三七() { }

	private UIScrollManager 丅丆下不丒世七丐丁() { }

	internal void 三业丄专丛丒丕一丈(Nullable<与丁东一丛丕不丄丞> 丞丟丙丅下万丒丙七) { }

	private void 丑一万专丑丙丁丆丛(LeaderboardsMiniGameCell 丗丞丏与万业丘专业) { }

	[CompilerGenerated]
	private int 丘丏一世且不丂丁丙() { }

	internal void 业一丙三下丛世下丛(Nullable<丐丝丂丄业下丗丂丆> 丞丟丙丅下万丒丙七) { }

	private void 丛下专三万下丟丏丄() { }

	internal Nullable<丐丝丂丄业下丗丂丆> 东世与丅万业丟丑丁() { }

	internal Nullable<与丁东一丛丕不丄丞> 东丞与丝下下世丌丝() { }

	private void 丝丙丈业丄丙丁丒丗() { }

}
