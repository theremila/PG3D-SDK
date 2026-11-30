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

		internal void 丌丆丕丝丛丈下丌丏(FrameResizer x) { }

		internal SkinItem 丌万专专业丒三世丛(KeyValuePair<String, SkinItem> kvp) { }

		internal void 世丅丐七丟丁丅丂丕(FrameResizer x) { }

	}

	[CompilerGenerated]
	private sealed class 丈业丞丈与丞丗一丌
	{
		public Action endAction; //Field offset: 0x10

		public 丈业丞丈与丞丗一丌() { }

		internal void 世丄且丕且丙丈丈业() { }

	}

	private enum 专万不且世万丘丂业 : int
	{
		None = 0,
		ShowLeague = 1,
		Close = 2,
	}

	[CompilerGenerated]
	private sealed class 专丒丌东丒且且万且 : IEnumerator<Object>, IEnumerator, IDisposable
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
		public 专丒丌东丒且且万且(int <>1__state) { }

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

	internal enum 丗且丕丞丗上万丛丙 : int
	{
		None = 0,
		SeasonEnd = 1,
		LeagueChange = 2,
	}

	[CompilerGenerated]
	private sealed class 丛三下丈丈丘上与三
	{
		public RatingLeague league; //Field offset: 0x10

		public 丛三下丈丈丘上与三() { }

		internal bool 丌业丐丅上世丒丂且(KeyValuePair<String, SkinItem> kvp) { }

	}

	private static SeasonEndView 下万丝丛业丁一丕丁; //Field offset: 0x0
	private const string 丟丗丞丄丈丘丅丕丒; //Field offset: 0x0
	private static Transform 三业丆丁丞下丒丌万; //Field offset: 0x8
	internal static bool 丂专丘丐一丑且丛丂; //Field offset: 0x10
	internal static bool 丟丝三丌世丞丕与丂; //Field offset: 0x11
	[CompilerGenerated]
	private static int <丕下丒世丐业东丘万>k__BackingField; //Field offset: 0x14
	private static Coroutine 丛丏与丕专一丕丝丐; //Field offset: 0x18
	private Action 东丙丄不丂丁一丂与; //Field offset: 0x20
	private Nullable<Boolean> 丗丐丑丕丁三丂丛丕; //Field offset: 0x28
	public 丗且丕丞丗上万丛丙 ViewState; //Field offset: 0x2C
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
	private 专万不且世万丘丂业 一丂丛丕丂丐丗丛万; //Field offset: 0x120
	private TournamentReward 一东丒丆丏丒丕不上; //Field offset: 0x128
	private IDisposable 世丅丘丁丗三丗丄丗; //Field offset: 0x130
	private int 与丁丆丐一世三且东; //Field offset: 0x138
	private int 丘丐世万丞丄丒丙世; //Field offset: 0x13C
	[SerializeField]
	private Camera cupsCamera; //Field offset: 0x140
	[SerializeField]
	private GameObject tapToContinueLableObject; //Field offset: 0x148

	public Transform 一丌且与专丂丘丄丞
	{
		 get { } //Length: 8
	}

	public UIBasicSprite[] 丆丆丒与丝丅东丄丏
	{
		 get { } //Length: 374
	}

	public AudioClip 上专且世丈三丂七专
	{
		 get { } //Length: 8
	}

	public AudioClip[] 丏丌丆与丌一上一万
	{
		 get { } //Length: 8
	}

	public AudioClip 丑下七与专东丂世与
	{
		 get { } //Length: 8
	}

	public static SeasonEndView 丒丘丆丒丟丕万东东
	{
		 get { } //Length: 54
	}

	internal static int 丗专丁专丈七丐丒下
	{
		[CompilerGenerated]
		internal get { } //Length: 54
		[CompilerGenerated]
		private set { } //Length: 59
	}

	public Transform 世丟丁丟下丝丆与丆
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

	public void HandleContinueClicked(object 丂且一丙丅丄丆丕下, EventArgs 三丆专丒丆丙丗丕上) { }

	private void OnDestroy() { }

	private void OnDisable() { }

	private void OnEnable() { }

	private void 一丞丌三东丅丑丆丙() { }

	private void 一丟丝丏且丆上世丅(TournamentReward 丐丄丗丑丗丁丆万丁) { }

	private string 丁不业上世丂丗七丕(RatingLeague 专丏不专丅世丙丂丘) { }

	private void 丅上下一下东且下丐() { }

	private void 丅丒上三丟丙万丛丙(TournamentReward 丕丟丈上丌且与丗丝) { }

	private string 丆丆三丒丛丈丅下丌(RatingLeague 专丏不专丅世丙丂丘) { }

	private void 上丌上丅丝丈丛丆丏() { }

	[IteratorStateMachine(typeof(专丒丌东丒且且万且))]
	private static IEnumerator 上丛丅一丌丂丄丙丙(Transform 三且一不丑丝丐万丏, Action 丑丏世万丆丘下丒丂, TournamentReward 丐丄丗丑丗丁丆万丁) { }

	private void 下上上丅丗三丗丅丈(OfferItem 丐丄丗丑丗丁丆万丁) { }

	private void 与丌丈丝专丒丅业业() { }

	private void 丐七丟丏丞丄丛丙丗(TournamentReward 丐丄丗丑丗丁丆万丁) { }

	private string 丐上丂万万丐丄七丐(RatingLeague 专丏不专丅世丙丂丘) { }

	[CompilerGenerated]
	internal static int 专七丌丂丏丗丐世世() { }

	private List<Texture> 专下丟丞丝七不丄丌(RatingLeague 专丏不专丅世丙丂丘, List<String> 万万下上世丝专丕丘) { }

	private void 丗丛七上且东丟上丈(Action 丈丒丐三丙丑丐丄万) { }

	private string 丕丒丏丗七丈下丟丛() { }

	private void 丛东丁丕丟世下万一() { }

	private void 丛丟三丁业丝丘丁七() { }

	private void 东丂丑万丐三丟丘丛() { }

	internal static void 东丈世丐丐万下丑丞(Transform 三且一不丑丝丐万丏, Action 丑丏世万丆丘下丒丂, TournamentReward 丐丄丗丑丗丁丆万丁) { }

	private void 丝丌丞丅万专丝丒上(ShieldView 丏丏丆丗万丌丙丏三, int 一丙丅丘东丗下丝丟, GameObject[] 丟丟上专丁丝丝东万) { }

	private void 丝业专丏丞业丝丕东() { }

	[CompilerGenerated]
	private static void 丟丅丛不丆丅丐一万(int 丞丟丟上七丗不下丐) { }

}
