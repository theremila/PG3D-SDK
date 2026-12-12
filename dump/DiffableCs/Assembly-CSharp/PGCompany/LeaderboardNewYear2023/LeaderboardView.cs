namespace PGCompany.LeaderboardNewYear2023;

public class LeaderboardView : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<丙丁丐丐丌万丛丆一, Boolean> <>9__49_0; //Field offset: 0x8
		public static Func<PlayerCellView, Boolean> <>9__57_0; //Field offset: 0x10
		public static Func<丙丁丐丐丌万丛丆一, Boolean> <>9__57_1; //Field offset: 0x18
		public static Func<丙丁丐丐丌万丛丆一, String> <>9__57_2; //Field offset: 0x20
		public static Action <>9__82_1; //Field offset: 0x28

		private static <>c() { }

		public <>c() { }

		internal void 三丂世丑丝一下丞与() { }

		internal bool 下丛三且丞丑丁丕不(PlayerCellView cell) { }

		internal string 丌丌丏丛丂万丕丆世(丙丁丐丐丌万丛丆一 player) { }

		internal bool 丛丂丞丂且与丄不东(丙丁丐丐丌万丛丆一 player) { }

		internal bool 丛三丒丞下丛一丟丁(丙丁丐丐丌万丛丆一 x) { }

	}

	[CompilerGenerated]
	private sealed class 且丗丁丙一与丂业丈 : IEnumerator<Object>, IEnumerator, IDisposable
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
		public 且丗丁丙一与丂业丈(int <>1__state) { }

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
	private sealed class 丙丘东丑丐丒丒丘且
	{
		public bool hasRewards; //Field offset: 0x10
		public List<上丕丂业丈丐七丆上> rewards; //Field offset: 0x18
		public Nullable<Int32> seasonNumber; //Field offset: 0x20

		public 丙丘东丑丐丒丒丘且() { }

		internal void 丄丄不东丈专丕万丟() { }

	}

	[CompilerGenerated]
	private static int <丑丂丌丈丝业与业与>k__BackingField; //Field offset: 0x0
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
	private MiniPoolMonoBehaviour 三丁且万一万丄且东; //Field offset: 0xE0
	[CanBeNull]
	private MiniPoolMonoBehaviour 专丑与不专丌丁七丝; //Field offset: 0xE8
	[CanBeNull]
	private LinkedList<MonoBehaviour> 与业七丐且下丑丛丄; //Field offset: 0xF0
	[CanBeNull]
	private UIWidget 丏万下上东丌上丐丅; //Field offset: 0xF8
	[CanBeNull]
	private 丅丙且丟且东一世专 丑丆丌丁七七七业丕; //Field offset: 0x100
	[CanBeNull]
	private 丗丗丒丕丕丑七丁丙 丒东丆且不丆不丟丞; //Field offset: 0x108
	private Nullable<Int32> 丏丞丈万且与丒丐丐; //Field offset: 0x110
	private Nullable<Int32> 丑丆与丅东丛丟一万; //Field offset: 0x118
	private Action 三万一丆丕丑业丒丙; //Field offset: 0x120
	private bool 与丆专丙丝丘丟与三; //Field offset: 0x128

	internal static int 丅与丈与丐丝世万丟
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

	private void 丁业丟丘丟丁丅丗专(丅丙且丟且东一世专 丒三且丗丂丐专不与) { }

	[CompilerGenerated]
	private void 丁东丝上丙丌下丐三() { }

	private void 丁东丝世丈丆丈丏业(丅丙且丟且东一世专 丒三且丗丂丐专不与) { }

	[IteratorStateMachine(typeof(且丗丁丙一与丂业丈))]
	private IEnumerator 丂丁丟且丑丗丈三丞() { }

	private bool 丂丞丏三丒丕丟丙丟(丗丗丒丕丕丑七丁丙 丛丝丁丂丕丈与一丌) { }

	internal void 七专丕丝丅下一丟丆(丗丗丒丕丕丑七丁丙 丛丝丁丂丕丈与一丌, bool 上丕世丅三东丂业与 = true) { }

	private void 丆万七专一三下丑丝() { }

	[CanBeNull]
	private PlayerCellView 万七丏丞丗丙一丄下() { }

	private void 三三七丕丅且丂且丌(RewardCellView 一丝东专七丂丟下七, 丆丞与丕丐下世下与 丏丌丙丈丁丁丕丂丆) { }

	[CompilerGenerated]
	private static void 三丌丂丌丛丟丝东且(int 丞丟丙丅下万丒丙七) { }

	private bool 上丗丈丗东丐丈丙世(丗丗丒丕丕丑七丁丙 丛丝丁丂丕丈与一丌) { }

	private void 上丕丆丟丂丛不下业(PlayerCellView 丗丞丏与万业丘专业, bool 三丂丆丐丌丛东丆与) { }

	internal static bool 下东万三丟丒丘且丈(Nullable<丐丗一丑丞丞下丑丏> 丐丄丈业丆七丆不丕) { }

	private void 下丟丈三丐丕丑丒丅() { }

	private void 丌专丛丆三丕丗丕七() { }

	private bool 丌丗丛万丐丌万丟丆(丗丗丒丕丕丑七丁丙 丛丝丁丂丕丈与一丌) { }

	private bool 不丂专丝丛三丌业丂(丗丗丒丕丕丑七丁丙 丛丝丁丂丕丈与一丌) { }

	private void 与下七丟上丝丒丁丝(丅丙且丟且东一世专 丒三且丗丂丐专不与, bool 上丕世丅三东丂业与) { }

	private void 丐丑上丛下丛丟丝丁(int 业东丑且七业下丘丏) { }

	private void 丒一专丆丕丁万不专() { }

	private void 专业丆丙丆丝万丑业() { }

	private bool 专丝丏业万三上专丙(丗丗丒丕丕丑七丁丙 丛丝丁丂丕丈与一丌) { }

	private void 丗丙与丘万丌不丞丗() { }

	internal void 丕丒丌丂七万丐丒丏(Action 世丒专专丞与丁七丗) { }

	internal void 世丂丝七七丂与丞与(Action 业万不丅丂且下丐一) { }

	private void 丘丟七世世丕业丆且() { }

	private bool 丙丁丕世且丄上丟万(丗丗丒丕丕丑七丁丙 丛丝丁丂丕丈与一丌) { }

	[CompilerGenerated]
	internal static int 丙丅专七丁丛丝丈丐() { }

	private bool 丙丆专丅下丝丈丑世(丗丗丒丕丕丑七丁丙 丛丝丁丂丕丈与一丌) { }

	private static void 丙丌世丟丘丁丏丙且(IEnumerable<MonoBehaviour> 丈丛东丟业丘丛丗丕, IEnumerable<Object> 下丞三下世丈三丐专) { }

	private void 丛丁丕上丂丑丈丗丈(丅丙且丟且东一世专 丒三且丗丂丐专不与) { }

	[CanBeNull]
	private RewardCellView 丛且专丐丕三丗不业() { }

	private void 东一丗丙丁三丟丝丘(丅丙且丟且东一世专 丒三且丗丂丐专不与) { }

	private static bool 东丛丙且丞丆丅丅丌(丅丙且丟且东一世专 丒三且丗丂丐专不与) { }

	private void 丝丂丘专丆一丘不丗(丄丏丟丏丒上与丅丝 与万且丒万不万七上) { }

	private void 丝七丗一丐丛丟丛丙() { }

	[CompilerGenerated]
	private bool 丞三丕丅专专三丈丆() { }

	internal bool 丞丕下丆世丄丞上丆() { }

	[CanBeNull]
	private LinkedList<Object> 丟丂丝丙丂丟丟下下(丅丙且丟且东一世专 丒三且丗丂丐专不与) { }

	private void 丟业丁下下丈七丙丙(int 不丂上丂不丞丏丟七) { }

}
