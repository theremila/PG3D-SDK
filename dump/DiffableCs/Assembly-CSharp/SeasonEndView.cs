//Type is in global namespace

public class SeasonEndView : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Action<FrameResizer> <>9__73_0; //Field offset: 0x8
		public static Action<FrameResizer> <>9__74_0; //Field offset: 0x10
		public static Func<KeyValuePair`2<String, SkinItem>, SkinItem> <>9__81_1; //Field offset: 0x18

		private static <>c() { }

		public <>c() { }

		internal void 丑专丝不业丅丘下丄(FrameResizer x) { }

		internal void 丛丅丏丄专不专丁丄(FrameResizer x) { }

		internal SkinItem 丛丆丐丗专丁丛丁丞(KeyValuePair<String, SkinItem> kvp) { }

	}

	internal enum 丁丑一丌一丙三丐七 : int
	{
		None = 0,
		SeasonEnd = 1,
		LeagueChange = 2,
	}

	[CompilerGenerated]
	private sealed class 不上且丁丐丑一丁丛
	{
		public Action endAction; //Field offset: 0x10

		public 不上且丁丐丑一丁丛() { }

		internal void 丐一丕业不专丘丏丙() { }

	}

	[CompilerGenerated]
	private sealed class 丐丙丕丕万上丒丕丘
	{
		public RatingLeague league; //Field offset: 0x10

		public 丐丙丕丕万上丒丕丘() { }

		internal bool 丑下万且丁七丒丐丆(KeyValuePair<String, SkinItem> kvp) { }

	}

	[CompilerGenerated]
	private sealed class 丘丞丕与丒丟丘下世 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public Transform _parent; //Field offset: 0x20
		public Action backAction; //Field offset: 0x28
		public TournamentReward reward; //Field offset: 0x30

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
		public 丘丞丕与丒丟丘下世(int <>1__state) { }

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

	private enum 东与丒丈丑丗丂丟丗 : int
	{
		None = 0,
		ShowLeague = 1,
		Close = 2,
	}

	private static SeasonEndView 上业三三专丝世业世; //Field offset: 0x0
	private const string 丁丂且下丏丟万丟万; //Field offset: 0x0
	private static Transform 不丘丗世丛丗丈不丏; //Field offset: 0x8
	internal static bool 上丂业丂且世丘上七; //Field offset: 0x10
	internal static bool 世丛丐丌丁丙丛丞丑; //Field offset: 0x11
	[CompilerGenerated]
	private static int <与丌丛丂专与专丟不>k__BackingField; //Field offset: 0x14
	private static Coroutine 丞丁且上与丁一丅七; //Field offset: 0x18
	private Action 不业丐丑七丐且丛三; //Field offset: 0x20
	private Nullable<Boolean> 不丛一七丛上七丅丄; //Field offset: 0x28
	public 丁丑一丌一丙三丐七 ViewState; //Field offset: 0x2C
	[Header("Titles")]
	public UILabel[] SeasonTitle; //Field offset: 0x30
	public UILabel[] LeagueTitle; //Field offset: 0x38
	public UILabel[] ResultPlace; //Field offset: 0x40
	public UILabel[] ResultScore; //Field offset: 0x48
	[Header("Subtitles")]
	public UILabel[] SeasonSubtitle; //Field offset: 0x50
	public UILabel[] LeagueSubtitle; //Field offset: 0x58
	public UILabel[] ScoreSubtitle; //Field offset: 0x60
	[Header("Reward panel titles")]
	public UILabel[] RewardTitle; //Field offset: 0x68
	public UILabel[] UnlockedItemsTitle; //Field offset: 0x70
	[Header("New league items")]
	[SerializeField]
	private GameObject[] _trophyItemsObjects; //Field offset: 0x78
	[SerializeField]
	private UIBasicSprite[] _trophyItemsTextures; //Field offset: 0x80
	[SerializeField]
	private UILabel[] _trophyItemsNames; //Field offset: 0x88
	[Header("Sounds")]
	[SerializeField]
	private AudioClip _anyLeagueUpSound; //Field offset: 0x90
	[SerializeField]
	private AudioClip _anyLeagueDownSound; //Field offset: 0x98
	[SerializeField]
	private AudioClip[] _leagueStaySounds; //Field offset: 0xA0
	[Header("Season rewards")]
	[SerializeField]
	internal InventoryItemView[] RewardObjects; //Field offset: 0xA8
	[Header("Shields")]
	[SerializeField]
	private ShieldView _oldShield; //Field offset: 0xB0
	[SerializeField]
	private ShieldView _newShield; //Field offset: 0xB8
	[SerializeField]
	private Transform _shieldsParent; //Field offset: 0xC0
	[SerializeField]
	private GameObject[] _shieldsOne; //Field offset: 0xC8
	[SerializeField]
	private GameObject[] _shieldsTwo; //Field offset: 0xD0
	[Header("Tables")]
	[SerializeField]
	private GameObject rewardObj; //Field offset: 0xD8
	[SerializeField]
	private UITable _rewardsTable; //Field offset: 0xE0
	[SerializeField]
	private UITable _itemsTable; //Field offset: 0xE8
	[Header("Animator")]
	public Animator InterfaceAnimator; //Field offset: 0xF0
	[Header("Targets for flying reward")]
	[SerializeField]
	private Transform targetCoins; //Field offset: 0xF8
	[SerializeField]
	private Transform targetGems; //Field offset: 0x100
	[SerializeField]
	[Space(10)]
	private FrameResizer[] _frameResizers; //Field offset: 0x108
	[SerializeField]
	private UILabel _resetTrophiesLeabel; //Field offset: 0x110
	[Space(10)]
	public ButtonHandler ButtonBackground; //Field offset: 0x118
	private 东与丒丈丑丗丂丟丗 与丂不丗丝下三丅丐; //Field offset: 0x120
	private TournamentReward 丁专丝丞丞世一丞三; //Field offset: 0x128
	private IDisposable 专上业且专丐专一丄; //Field offset: 0x130
	private int 丐万七三下丐丘丝丏; //Field offset: 0x138
	private int 下专丙与东丛丆丒丛; //Field offset: 0x13C
	[SerializeField]
	private Camera cupsCamera; //Field offset: 0x140
	[SerializeField]
	private GameObject tapToContinueLableObject; //Field offset: 0x148

	public UIBasicSprite[] 丄丂业万与丘专丁丞
	{
		 get { } //Length: 374
	}

	public AudioClip 三不丐且丑丒丟上丈
	{
		 get { } //Length: 8
	}

	public static SeasonEndView 丑一三丏不丞上丅万
	{
		 get { } //Length: 54
	}

	public Transform 丑丝丛且丕丏东七丌
	{
		 get { } //Length: 8
	}

	internal static int 丕不不丙丐万丌丝丙
	{
		[CompilerGenerated]
		internal get { } //Length: 54
		[CompilerGenerated]
		private set { } //Length: 59
	}

	public AudioClip 世万三下不丆专丝丆
	{
		 get { } //Length: 8
	}

	public Transform 丝丌丐世丏丟丙世丐
	{
		 get { } //Length: 8
	}

	public AudioClip[] 丞东丈丒丛不三丆丒
	{
		 get { } //Length: 8
	}

	public SeasonEndView() { }

	private void Awake() { }

	public void Close() { }

	public static SeasonEndView get_Instance() { }

	public AudioClip get_LeagueDownClip() { }

	public AudioClip[] get_LeagueStayClips() { }

	public AudioClip get_LeagueUpClip() { }

	public Transform get_TargetCoins() { }

	public Transform get_TargetGems() { }

	public UIBasicSprite[] get_TrophyItemsTextures() { }

	public void HandleContinueClicked(object 丑丝东不且丂七且丞, EventArgs 丝一丒丙丕丄一丙丙) { }

	private void OnDestroy() { }

	private void OnDisable() { }

	private void OnEnable() { }

	private void 丂一三丛专丏丄东丐(ShieldView 丄上丄丛丛下世丄丟, int 三丘世丗丌东丘丄丁, GameObject[] 万与丏下万丛丞与不) { }

	private string 丂丕丆且七丐不丞与(RatingLeague 丟丅丄与专上丆丙三) { }

	private void 丆丐东丛丐丟专丞丛(Action 丗丟丘不万丁丝上丅) { }

	private void 万丕丞丏丒七丒丛专() { }

	private void 三业丛丁丟丞且与丈(TournamentReward 与丟丒下上世丒丗上) { }

	[CompilerGenerated]
	internal static int 上丆丌且丛丛上丄上() { }

	private void 丌丌丏且与丝丗丗丁() { }

	private void 丌丗专丈不丗丁丟丕() { }

	[IteratorStateMachine(typeof(丘丞丕与丒丟丘下世))]
	private static IEnumerator 与丏丈丄丄不丘丕丏(Transform 丟丅丂东业不三丙三, Action 丝丁丘丙世丐东丅下, TournamentReward 与丟丒下上世丒丗上) { }

	[CompilerGenerated]
	private static void 丏丏丙不专丄丌万丑(int 丞丟丙丅下万丒丙七) { }

	private void 丑下丁丕丙不万丟丑() { }

	private void 丒万丑丅丟丁丘丝丙() { }

	private string 丒丐丁丁丗丙丑且上(RatingLeague 丟丅丄与专上丆丙三) { }

	private string 丗业丝且不下丒业丕(RatingLeague 丟丅丄与专上丆丙三) { }

	private void 丕丅专一且世丟丈丏() { }

	internal static void 业丏丅七丟一丅世丝(Transform 丟丅丂东业不三丙三, Action 丝丁丘丙世丐东丅下, TournamentReward 与丟丒下上世丒丗上) { }

	private void 业丕不丌与东世丞不(TournamentReward 三不丄丕东丐丁丕三) { }

	private string 丛丛丈下三不专下丁() { }

	private void 东丝丄丝上丙丏丂丙(OfferItem 与丟丒下上世丒丗上) { }

	private void 丞丕不丂丟丝上丁不() { }

	private List<Texture> 丟一丗丏丙丑丏且丏(RatingLeague 丟丅丄与专上丆丙三, List<String> 丟专三丑丛与一丛丑) { }

	private void 丟与丙丝三丂丒丁世(TournamentReward 与丟丒下上世丒丗上) { }

	private void 丟业上世丝丌万七丁() { }

}
