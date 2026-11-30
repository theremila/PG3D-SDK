namespace PGCompany.LeaderboardNewYear2023;

public class LeaderboardView : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<丗下与东丐丗丕与业, Boolean> <>9__49_0; //Field offset: 0x8
		public static Func<PlayerCellView, Boolean> <>9__57_0; //Field offset: 0x10
		public static Func<丗下与东丐丗丕与业, Boolean> <>9__57_1; //Field offset: 0x18
		public static Func<丗下与东丐丗丕与业, String> <>9__57_2; //Field offset: 0x20
		public static Action <>9__82_1; //Field offset: 0x28

		private static <>c() { }

		public <>c() { }

		internal void 与与丞丙丏三东丂七() { }

		internal string 与丝万不丙丛丌丌丟(丗下与东丐丗丕与业 player) { }

		internal bool 丐业且丆丆丁丝丒三(丗下与东丐丗丕与业 player) { }

		internal bool 丗丁丞丛专专七丕丗(丗下与东丐丗丕与业 x) { }

		internal bool 丝丝专丝七丝丑丄业(PlayerCellView cell) { }

	}

	[CompilerGenerated]
	private sealed class 业与与丘丂丟七万丝 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public LeaderboardView <>4__this; //Field offset: 0x20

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
		public 业与与丘丂丟七万丝(int <>1__state) { }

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
	private sealed class 东丙丐下丅上且一丗
	{
		public bool hasRewards; //Field offset: 0x10
		public List<丂七丙丟丛东丄丑丑> rewards; //Field offset: 0x18
		public Nullable<Int32> seasonNumber; //Field offset: 0x20

		public 东丙丐下丅上且一丗() { }

		internal void 三丝不丒丞丄丙与丏() { }

	}

	[CompilerGenerated]
	private static int <丅丂丁上丂下丝丏丄>k__BackingField; //Field offset: 0x0
	[SerializeField]
	private UIScrollView _uiScrollView; //Field offset: 0x20
	[SerializeField]
	private ScrollViewHelper _scrollViewHelper; //Field offset: 0x28
	[SerializeField]
	private PlayerCellView _floatingTopPlayerCell; //Field offset: 0x30
	[SerializeField]
	private PlayerCellView _floatingBottomPlayerCell; //Field offset: 0x38
	[SerializeField]
	private PlayerCellView _notInTopPlayerCell; //Field offset: 0x40
	[SerializeField]
	private RewardCellView _participationRewardCell; //Field offset: 0x48
	[SerializeField]
	private PlayerCellView _playerCellInScrollPrefab; //Field offset: 0x50
	[SerializeField]
	private RewardCellView _rewardCellInScrollPrefab; //Field offset: 0x58
	[SerializeField]
	private WidgetLayout _scrollWidgetLayout; //Field offset: 0x60
	[SerializeField]
	private bool _alignScrollToTop; //Field offset: 0x68
	[SerializeField]
	private int _scrollShrinkWithoutParticipationReward; //Field offset: 0x6C
	[Header("Когда нет данных о лидерборде")]
	[SerializeField]
	private GameObject _pendingLeaderboard; //Field offset: 0x70
	[SerializeField]
	private GameObject _playOneMatchMessage; //Field offset: 0x78
	[SerializeField]
	private GameObject _dafault_state; //Field offset: 0x80
	[SerializeField]
	private AbstractLeaderboardEndView _leaderboardEndView; //Field offset: 0x88
	[SerializeField]
	private GameObject _whenLeaderboardEnded; //Field offset: 0x90
	[SerializeField]
	private GameObject _waitingResultsOverlay; //Field offset: 0x98
	[SerializeField]
	private GameObject _eventEndedOverlay; //Field offset: 0xA0
	[SerializeField]
	private GameObject _playOneMatchInSeasonOverlay; //Field offset: 0xA8
	[SerializeField]
	private GameObject _collectFirstMatchRewardOverlay; //Field offset: 0xB0
	[CanBeNull]
	[SerializeField]
	private TimerUI _resetTimer; //Field offset: 0xB8
	[CanBeNull]
	[SerializeField]
	private GameObject _hintButtonForTimer; //Field offset: 0xC0
	[CanBeNull]
	[SerializeField]
	private GameObject _tabsWithLeaderboards; //Field offset: 0xC8
	[CanBeNull]
	[Header("Турнир: блок «Мой результат» и закреплённая строка награды тира")]
	[SerializeField]
	private MyResultBlockView _myResultBlock; //Field offset: 0xD0
	[CanBeNull]
	[SerializeField]
	private RewardCellView _pinnedTierRewardCell; //Field offset: 0xD8
	[CanBeNull]
	private MiniPoolMonoBehaviour 丂丈不丘一下丗丗与; //Field offset: 0xE0
	[CanBeNull]
	private MiniPoolMonoBehaviour 东丄丆丗不上丛一且; //Field offset: 0xE8
	[CanBeNull]
	private LinkedList<MonoBehaviour> 丙丟丏丏丘一丘三丟; //Field offset: 0xF0
	[CanBeNull]
	private UIWidget 丂一与丅丒业丈丅丒; //Field offset: 0xF8
	[CanBeNull]
	private 丟专丙丏丏丈丄丂一 世下丘三丞丐丏且不; //Field offset: 0x100
	[CanBeNull]
	private 丂下丆业丟且与专丈 丐丟丕上上东丛三丄; //Field offset: 0x108
	private Nullable<Int32> 丁丐丟丝丆一世丞丁; //Field offset: 0x110
	private Nullable<Int32> 丆一丅世丗丄丞丑一; //Field offset: 0x118
	private Action 七丏丛上丈专丑丌丘; //Field offset: 0x120
	private bool 丈丏与丒业业丌且丁; //Field offset: 0x128

	internal static int 丅专丞且上丁丗丐万
	{
		[CompilerGenerated]
		internal get { } //Length: 53
		[CompilerGenerated]
		private set { } //Length: 58
	}

	public LeaderboardView() { }

	private void Awake() { }

	private void OnDisable() { }

	private void OnEnable() { }

	public void U_CollectFirstMatchReward() { }

	public void U_ScrollToMyPlayer() { }

	public void U_ScrollToMyRow() { }

	public void U_ScrollToTop() { }

	private void Update() { }

	private static void 丁丄三丆丁丝丅一且(IEnumerable<MonoBehaviour> 丐丆七一一七七丒丐, IEnumerable<Object> 下三一丛丑丐丐丟丆) { }

	private void 丁丘丌丘丆丞万不丂() { }

	private void 丂丟七丆世专且丅丝() { }

	internal static bool 七与世丕上东丑上业(Nullable<丆丛丟丅丄专丙丄丞> 专万丁丌且丌万丟丘) { }

	private void 七丒丛与上丞丈丆世() { }

	internal void 丄一下丙丆丂专丛丕(丂下丆业丟且与专丈 丗东丛丌丌丙且丞丟, bool 丙世丞万丙业上丈且 = true) { }

	private void 丆不专丘丈不丘不三() { }

	private void 丆专与丁丌三丂丅丂() { }

	internal void 万丑丅丕丝业上丁丑(Action 东万丄丈丏丕专不丕) { }

	private void 万丒丂且丆丞丒丈上(丟专丙丏丏丈丄丂一 丕三丐丄丅专丝丄东) { }

	private void 丈丆丞上一丆丑下丕(int 丝与下丄一丅不下万) { }

	[CompilerGenerated]
	private static void 丈上三丒丂丘丛三丗(int 丞丟丟上七丗不下丐) { }

	private void 丈丛丐丁丈与丛三丆(丟专丙丏丏丈丄丂一 丕三丐丄丅专丝丄东) { }

	private void 丈东丁东世丞业丙丒(上丑丕万且丄与万丁 七丟丟丈丂东丐万万) { }

	private bool 上丌上丘不丌丛丕丛(丂下丆业丟且与专丈 丗东丛丌丌丙且丞丟) { }

	private static bool 下丞丂与一且丑丂丅(丟专丙丏丏丈丄丂一 丕三丐丄丅专丝丄东) { }

	private bool 丌丘丒丗丁丅专且业(丂下丆业丟且与专丈 丗东丛丌丌丙且丞丟) { }

	private bool 不丕与丟七万专丆且(丂下丆业丟且与专丈 丗东丛丌丌丙且丞丟) { }

	[CompilerGenerated]
	internal static int 丐专三专三一丐丂万() { }

	private void 丒丂丝丛丙丛丒万丅(RewardCellView 丐丄丄丟丈丁丘不专, 三丞丘七且丝丒丅丅 专丂丌丈丐丝世丑丟) { }

	private bool 丒丆丂丈丗丝丑丁业(丂下丆业丟且与专丈 丗东丛丌丌丙且丞丟) { }

	private bool 丒世丐丗一丌专丕业(丂下丆业丟且与专丈 丗东丛丌丌丙且丞丟) { }

	private void 丗与丏丟一东丟丛东(int 三丞一且丛上东上专) { }

	private void 丗丞专万且世丕丞世(丟专丙丏丏丈丄丂一 丕三丐丄丅专丝丄东) { }

	private bool 且三专丛丄丑丟丗不(丂下丆业丟且与专丈 丗东丛丌丌丙且丞丟) { }

	private void 且专丛专丐业七七丄(丟专丙丏丏丈丄丂一 丕三丐丄丅专丝丄东) { }

	[IteratorStateMachine(typeof(业与与丘丂丟七万丝))]
	private IEnumerator 丕丅世世业七丐不七() { }

	[CompilerGenerated]
	private void 丕丌丐万东丞丕上丗() { }

	private bool 丕丞丙丝与世三丒万(丂下丆业丟且与专丈 丗东丛丌丌丙且丞丟) { }

	[CanBeNull]
	private PlayerCellView 世与世丅丝三丅不丏() { }

	internal void 丘且丕丅丕万丑且一(Action 丂丗丌丞上东丐业丂) { }

	internal bool 丘丛丛丕丁丄丝下专() { }

	[CanBeNull]
	private RewardCellView 丙万丄丑业东与与丑() { }

	private void 业丏上丏丛丞万一专(丟专丙丏丏丈丄丂一 丕三丐丄丅专丝丄东, bool 丙世丞万丙业上丈且) { }

	[CanBeNull]
	private LinkedList<Object> 业丑丒丞一丂丆丁丝(丟专丙丏丏丈丄丂一 丕三丐丄丅专丝丄东) { }

	private void 业丞丞丕丒下丝世丛() { }

	private void 丛丝丏丝一且丑一丙() { }

	[CompilerGenerated]
	private bool 东业东且三丞一丏丝() { }

	private void 丞三丕丂业东丐丒一() { }

	private void 丞三丞不不三三丘丆(PlayerCellView 丐下丝丁丁丏丆万丁, bool 丑丏丝业丈丂一丙上) { }

}
