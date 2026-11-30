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

		internal int 丌丂不丄世丟丕下丛(LeaderboardsMiniGameDataRow d) { }

		internal int 专丅丆丙丄七上万业(LeaderboardsMiniGameDataRow d) { }

		internal bool 世七丆业专丏丝一一(LeaderboardsMiniGameDataRow i) { }

		internal void 丝与丕一丆丆丆丆丘(bool b) { }

	}

	[CompilerGenerated]
	private sealed class 丁万丄且万业丅东专 : IEnumerator<Object>, IEnumerator, IDisposable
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
		public 丁万丄且万业丅东专(int <>1__state) { }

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
	private sealed class 丒丁上丕下丘丕丅七
	{
		public int playerId; //Field offset: 0x10

		public 丒丁上丕下丘丕丅七() { }

		internal bool 万丙丑丕下万与不丞(LeaderboardsMiniGameDataRow r) { }

	}

	private Nullable<业与东丞七丛万且丝> 丁丄丙丟丟丒一丕丏; //Field offset: 0x20
	private Nullable<且业专丞专丄一上丌> 不丅丌七万丁上丞丘; //Field offset: 0x28
	private bool 丆丏世丛东丐丈上丒; //Field offset: 0x30
	private int 七丌丄丑丐丄与下三; //Field offset: 0x34
	private bool 丕丅七丆上丘不世七; //Field offset: 0x38
	private List<LeaderboardsMiniGameDataRow> 上丐七七三业上与万; //Field offset: 0x40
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

	internal Nullable<业与东丞七丛万且丝> 下与专丕东丌丞丙丟
	{
		internal get { } //Length: 5
		internal set { } //Length: 165
	}

	internal Nullable<且业专丞专丄一上丌> 丌丙丟东一丛三丘丐
	{
		internal get { } //Length: 5
		internal set { } //Length: 322
	}

	private UIScrollManager 丟与丏下丘丑丁且丂
	{
		private get { } //Length: 114
	}

	public LeaderboardsMiniGameController() { }

	private void Awake() { }

	private void LateUpdate() { }

	private void OnDestroy() { }

	public void U_ShowFriends() { }

	public void U_ShowTop() { }

	public void UpdateView() { }

	internal void 丁丆丂下丑丈丛世丄(Nullable<业与东丞七丛万且丝> 丞丟丟上七丗不下丐) { }

	private void 三上丄丕丆专丌七丆() { }

	[CompilerGenerated]
	private int 三丙丘上业一业业下() { }

	private void 上专丟丌不丕与丆丒(GameObject 丝世一业丐丁丂七丙, int 与下七丁丅丞万丈丗) { }

	internal Nullable<业与东丞七丛万且丝> 丏丛丒丗七丛上丝丄() { }

	internal void 丒丅丟万世丐丆万七(Nullable<且业专丞专丄一上丌> 丞丟丟上七丗不下丐) { }

	private void 丒丗且不丄下丑丟世() { }

	internal Nullable<且业专丞专丄一上丌> 丗丐丒丁丗一丐上且() { }

	private UIScrollManager 丙与丌丙丄丗丒专丈() { }

	private void 业东不丅丝专丈东万(LeaderboardsMiniGameCell 丐下丝丁丁丏丆万丁) { }

	[IteratorStateMachine(typeof(丁万丄且万业丅东专))]
	private IEnumerator 丟专丙丁丏丂上丆丄() { }

}
