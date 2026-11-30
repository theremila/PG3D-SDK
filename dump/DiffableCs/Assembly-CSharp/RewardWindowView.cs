//Type is in global namespace

public class RewardWindowView : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Action<DetailsCounter> <>9__164_0; //Field offset: 0x8
		public static Action<ShardCounter> <>9__164_1; //Field offset: 0x10
		public static Action<ItemCounter> <>9__164_2; //Field offset: 0x18
		public static Func<TournamentController, TournamentReward> <>9__172_0; //Field offset: 0x20
		public static Func<ShardCounter, Boolean> <>9__175_0; //Field offset: 0x28
		public static Func<DetailsCounter, Boolean> <>9__175_1; //Field offset: 0x30
		public static Func<ItemCounter, Boolean> <>9__175_2; //Field offset: 0x38

		private static <>c() { }

		public <>c() { }

		internal void 丂丙丑专丏丕丁世丈(ItemCounter x) { }

		internal bool 丄丈丅三与丌丙丙不(DetailsCounter counter) { }

		internal TournamentReward 万丘东丞丙与上丈业(TournamentController x) { }

		internal bool 丌世丕东丕丌丄东且(ShardCounter counter) { }

		internal void 与不不丏丐下与丒丈(ShardCounter x) { }

		internal bool 丒下丐业上万丗丝业(ItemCounter go) { }

		internal void 丒丘上丟丂丏丆不上(DetailsCounter x) { }

	}

	[CompilerGenerated]
	private sealed class 丆且丕七丅丐七丈丒 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public Animator anim; //Field offset: 0x20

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
		public 丆且丕七丅丐七丈丒(int <>1__state) { }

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

	private const string 丆丅丘丒丆丌不丅丞; //Field offset: 0x0
	private const string 丕丞丌业丕丅不丅不; //Field offset: 0x0
	[SerializeField]
	private UIBasicSprite battlePassReward; //Field offset: 0x20
	[SerializeField]
	private UIBasicSprite pixelPassCurrencyReward; //Field offset: 0x28
	[SerializeField]
	private UIBasicSprite pixelPassExpReward; //Field offset: 0x30
	[SerializeField]
	private UIBasicSprite detailsReward; //Field offset: 0x38
	[SerializeField]
	private UIBasicSprite detailsGear; //Field offset: 0x40
	[SerializeField]
	private UIBasicSprite moduleChestReward; //Field offset: 0x48
	public CountingLabel clanMedalsCounter; //Field offset: 0x50
	public CountingLabel bpCurrencyCounter; //Field offset: 0x58
	public CountingLabel pixelPassCurrencyCounter; //Field offset: 0x60
	public CountingLabel pixelPassExpCounter; //Field offset: 0x68
	public CountingLabel detailsCounter; //Field offset: 0x70
	public CountingLabel moduleChestCounter; //Field offset: 0x78
	[SerializeField]
	private UIBasicSprite clanReward; //Field offset: 0x80
	[Header("Объекты с анимацией цифр награды")]
	public CountingLabel coinsCounter; //Field offset: 0x88
	public CountingLabel gemsByGemsHarvesterCounter; //Field offset: 0x90
	[SerializeField]
	private UIBasicSprite coinsReward; //Field offset: 0x98
	[SerializeField]
	private UIBasicSprite gemsReward; //Field offset: 0xA0
	[SerializeField]
	private UIBasicSprite itemReward; //Field offset: 0xA8
	[SerializeField]
	private UIBasicSprite adventCalendarCurrencyReward; //Field offset: 0xB0
	[SerializeField]
	private UIBasicSprite winterEvent2023LeaderboardPointsReward; //Field offset: 0xB8
	[SerializeField]
	private UIBasicSprite springEvent2023PartOneLeaderboardPointsReward; //Field offset: 0xC0
	[SerializeField]
	private UIBasicSprite springEvent2023PartTwoLeaderboardPointsReward; //Field offset: 0xC8
	[SerializeField]
	private UIBasicSprite springEvent2023PartTwoCurrencyReward; //Field offset: 0xD0
	[SerializeField]
	private UIBasicSprite gemsByGemsHarvesterReward; //Field offset: 0xD8
	[SerializeField]
	private UIBasicSprite balanceBrawlLeaderboardPointReward; //Field offset: 0xE0
	[SerializeField]
	private GameObject objectEventChestSpinReward; //Field offset: 0xE8
	[SerializeField]
	private UIBasicSprite spriteEventChestSpinReward; //Field offset: 0xF0
	[SerializeField]
	private PiggyProgressView _piggyProgressView; //Field offset: 0xF8
	[SerializeField]
	private Texture armRaceModePointsIcon; //Field offset: 0x100
	private UIBasicSprite 丅丒且丐丝丑丞丆专; //Field offset: 0x108
	private UILabel[] 不丌下丏万丕丌丕丙; //Field offset: 0x110
	private bool 丞丘丈丘丒丟与丝业; //Field offset: 0x118
	private bool 丂丆万丌丄丗业丆丞; //Field offset: 0x119
	private bool 东丛丁丐丕丟丄丑丕; //Field offset: 0x11A
	private bool 专东丛丏东与丛三不; //Field offset: 0x11B
	private bool 丏专七丂丟丏丕丝丁; //Field offset: 0x11C
	private bool 丟丟丞丄丗东丌万丑; //Field offset: 0x11D
	private bool 上与丂下丟世万丛专; //Field offset: 0x11E
	private bool 丐丒业与丛丘专东万; //Field offset: 0x11F
	private bool 下不丛七专丑丌丈丈; //Field offset: 0x120
	public float countingDuration; //Field offset: 0x124
	[SerializeField]
	private UIBasicSprite eventReward; //Field offset: 0x128
	public CountingLabel expCounter; //Field offset: 0x130
	public CountingLabel eventCounter; //Field offset: 0x138
	[SerializeField]
	private UIBasicSprite expReward; //Field offset: 0x140
	public FrameResizer frameReward; //Field offset: 0x148
	[SerializeField]
	private GameObject goToClans; //Field offset: 0x150
	[SerializeField]
	private UIBasicSprite trophyReward; //Field offset: 0x158
	[SerializeField]
	private GameObject goToClansToOpenChests; //Field offset: 0x160
	[SerializeField]
	private GameObject goToModulesChests; //Field offset: 0x168
	[Header("Звук для наград с анимациями")]
	public AudioClip labelSound; //Field offset: 0x170
	[Header("универсальный счетчик для осколков")]
	[SerializeField]
	private ShardCounter _templateEventItemReward; //Field offset: 0x178
	private Dictionary<Int32, ShardCounter> 不丛不专丟七丅一与; //Field offset: 0x180
	[Header("универсальный счетчик для деталей")]
	[SerializeField]
	private DetailsCounter _templateEventDetailsReward; //Field offset: 0x188
	private Dictionary<Int32, DetailsCounter> 与丙上丄丂专丛丆丂; //Field offset: 0x190
	[Header("универсальный счетчик для предметов")]
	[SerializeField]
	private ItemCounter _itemCounterExample; //Field offset: 0x198
	[CanBeNull]
	private Dictionary<Int32, ItemCounter> 丏丄丏且三一三七丂; //Field offset: 0x1A0
	[Header("Лейблы к наградам")]
	[SerializeField]
	private UILabel[] rewardBattleaPassCurrencyLabel; //Field offset: 0x1A8
	[SerializeField]
	private UILabel[] rewardPixelPassCurrencyLabel; //Field offset: 0x1B0
	[SerializeField]
	private UILabel[] rewardPixelPassExpLabel; //Field offset: 0x1B8
	[SerializeField]
	private UILabel[] itemRewardLabel; //Field offset: 0x1C0
	[SerializeField]
	private UILabel[] rewardGemsLabel; //Field offset: 0x1C8
	[SerializeField]
	private UILabel[] rewardClanCurrencyLabel; //Field offset: 0x1D0
	[SerializeField]
	private UILabel[] rewardWinterEvent2023LeaderboardPointsLabel; //Field offset: 0x1D8
	[SerializeField]
	private UILabel[] rewardSpringEvent2023PartOneLeaderboardPointsLabel; //Field offset: 0x1E0
	[SerializeField]
	private UILabel[] rewardSpringEvent2023PartTwoLeaderboardPointsLabel; //Field offset: 0x1E8
	[SerializeField]
	private UILabel[] rewardSpringEvent2023PartTwoRewardCurrencyLabel; //Field offset: 0x1F0
	[SerializeField]
	private UILabel[] gemsByGemsHarvesterRewardLabel; //Field offset: 0x1F8
	[SerializeField]
	private UILabel[] balanceBrawlLeaderboardPointsLabel; //Field offset: 0x200
	[SerializeField]
	private UILabel bonusForVideoLabel; //Field offset: 0x208
	[SerializeField]
	private UILabel[] rewardCoinsLabel; //Field offset: 0x210
	[SerializeField]
	private UILabel[] rewardEventCurrencyLabel; //Field offset: 0x218
	[SerializeField]
	private UILabel[] rewardExperienceLabel; //Field offset: 0x220
	[SerializeField]
	private UILabel[] rewardTrophiesLabel; //Field offset: 0x228
	[SerializeField]
	private UILabel[] rewardSniperEventCurrencyLabel; //Field offset: 0x230
	[SerializeField]
	private UILabel[] rewardTrophyLabel; //Field offset: 0x238
	[SerializeField]
	private UIBasicSprite sniperEventReward; //Field offset: 0x240
	[SerializeField]
	private UIBasicSprite spriteGoToClansToOpenChests; //Field offset: 0x248
	[SerializeField]
	private Transform targetCoins; //Field offset: 0x250
	[SerializeField]
	private Transform targetExp; //Field offset: 0x258
	[SerializeField]
	private GameObject trophyRoadBar; //Field offset: 0x260
	[SerializeField]
	private UIBasicSprite trophyRoadBarFill; //Field offset: 0x268
	[SerializeField]
	private UILabel trophyRoadBarLabel; //Field offset: 0x270
	[SerializeField]
	private Transform targetTrophyRoad; //Field offset: 0x278
	[SerializeField]
	private UIBasicSprite[] trophyItems; //Field offset: 0x280
	private bool 且丏专万东业丝丘丐; //Field offset: 0x288
	[Header("Объекты наград с анимациями")]
	public GameObject x2Daily; //Field offset: 0x290
	public GameObject x2Advert; //Field offset: 0x298
	public GameObject x2Siege; //Field offset: 0x2A0
	public GameObject x2Vip; //Field offset: 0x2A8
	public GameObject xMapEvent; //Field offset: 0x2B0
	[SerializeField]
	private GameObject X2Squads; //Field offset: 0x2B8
	public GameObject Vip20; //Field offset: 0x2C0
	[FormerlySerializedAs("ExpBuff")]
	public GameObject Booster; //Field offset: 0x2C8
	public GameObject GemsHarvester; //Field offset: 0x2D0

	public UIBasicSprite 一丞丘不丄东丅丄丒
	{
		 get { } //Length: 5
	}

	public UIBasicSprite 丁丁专丙丐东与丛丅
	{
		 get { } //Length: 8
	}

	public UIBasicSprite 丁丝业丘东丅丗丏丗
	{
		 get { } //Length: 8
	}

	public UIBasicSprite 丂丈且丟世丅世万专
	{
		 get { } //Length: 5
	}

	public UIBasicSprite 丂丌丟丟且丘世丗上
	{
		 get { } //Length: 8
	}

	public GameObject 丂丐丁世丘下丐一丅
	{
		 get { } //Length: 8
	}

	public UIBasicSprite 七世丕下丄丂三丘丟
	{
		 get { } //Length: 5
	}

	public UIBasicSprite 丄七丈丟丈世丂丆丝
	{
		 get { } //Length: 8
	}

	public GameObject 丄三丒丒丞下业丁丕
	{
		 get { } //Length: 8
	}

	public UIBasicSprite 丆丏丌丄丞丟丐丈万
	{
		 get { } //Length: 8
	}

	public UIBasicSprite 丆丕丌丈万专丛丁丙
	{
		 get { } //Length: 8
	}

	public UIBasicSprite 丈丝上丌万三丂东不
	{
		 get { } //Length: 8
	}

	public UIBasicSprite 三丙丈丁不丒不丞上
	{
		 get { } //Length: 8
	}

	public GameObject 上专丒三丒丞丗丟丄
	{
		 get { } //Length: 8
	}

	private static CultureInfo 上专东下丏万下一七
	{
		private get { } //Length: 64
	}

	public UIBasicSprite 丌三且七三且三丏丗
	{
		 get { } //Length: 119
	}

	public Transform 丏丝丕丞业丏丁丏丐
	{
		 get { } //Length: 8
	}

	public UIBasicSprite 专下丅东丞丟与丑万
	{
		 get { } //Length: 8
	}

	public UIBasicSprite 丗万万丆与丏丈三丐
	{
		 get { } //Length: 5
	}

	public UIBasicSprite 且丘丆丕下丂丁丑东
	{
		 get { } //Length: 8
	}

	public Transform 世丌丞丘丂上丌世与
	{
		 get { } //Length: 8
	}

	public Transform 世丟丁丟下丝丆与丆
	{
		 get { } //Length: 8
	}

	public UIBasicSprite 丙丑丘与丅丌丈上专
	{
		 get { } //Length: 8
	}

	public UIBasicSprite 业业专东丞丞丐上丅
	{
		 get { } //Length: 119
	}

	public UIBasicSprite 丛丂丟七丁丒专丝丝
	{
		 get { } //Length: 119
	}

	public UIBasicSprite[] 丛万丆东业丏业丝丏
	{
		 get { } //Length: 394
	}

	public UIBasicSprite 丛不丟丁丈丗丌丕丕
	{
		 get { } //Length: 5
	}

	public UIBasicSprite 丞丅丄丌下丛七丌下
	{
		 get { } //Length: 8
	}

	public GameObject 丞万上三丈业东专下
	{
		 get { } //Length: 8
	}

	public UIBasicSprite 丞丈七丒七丐丟丟丒
	{
		 get { } //Length: 8
	}

	public UIBasicSprite 丞丞业与万三七上上
	{
		 get { } //Length: 5
	}

	public RewardWindowView() { }

	public bool AnyRewardIsActive() { }

	public void DisableRewardAnimations() { }

	public void DisableRewards() { }

	public void DisableTrophies() { }

	public bool EnableRewardAnimationForType(东丑丕丂丅丆丁三丌 专万丁丌且丌万丟丘) { }

	public UIBasicSprite get_BalanceBrawlLeaderboardPointsReward() { }

	public UIBasicSprite get_BattlePassReward() { }

	public UIBasicSprite get_ClanReward() { }

	public UIBasicSprite get_CoinsReward() { }

	public UIBasicSprite get_DetailsGear() { }

	public UIBasicSprite get_DetailsReward() { }

	public GameObject get_EventChestReward() { }

	public UIBasicSprite get_EventReward() { }

	public UIBasicSprite get_ExpReward() { }

	public UIBasicSprite get_GemsByGemsHarvesterReward() { }

	public UIBasicSprite get_GemsReward() { }

	public GameObject get_GoToArmoryToModuleChests() { }

	public GameObject get_GoToClans() { }

	public GameObject get_GoToClansToOpenChests() { }

	public UIBasicSprite get_ItemReward() { }

	public UIBasicSprite get_ModuleChestReward() { }

	public UIBasicSprite get_PixelPassCurrencyReward() { }

	public UIBasicSprite get_PixelPassExpReward() { }

	public UIBasicSprite get_SniperEventReward() { }

	public UIBasicSprite get_SpringEvent2023PartOneLeaderboardPointsReward() { }

	public UIBasicSprite get_SpringEvent2023PartTwoCurrencyReward() { }

	public UIBasicSprite get_SpringEvent2023PartTwoLeaderboardPointsReward() { }

	public UIBasicSprite get_SpriteEventChestReward() { }

	public UIBasicSprite get_SpriteGoToClansToOpenChests() { }

	public Transform get_TargetCoins() { }

	public Transform get_TargetExp() { }

	public Transform get_TargetTrophyRoad() { }

	public UIBasicSprite[] get_TrophyItems() { }

	public UIBasicSprite get_TrophyReward() { }

	public UIBasicSprite get_WinterEvent2023LeaderboardPointsReward() { }

	public GameObject GetRewardFrameForType(东丑丕丂丅丆丁三丌 专万丁丌且丌万丟丘) { }

	public bool IsCounting() { }

	public void ResetFlags() { }

	public void Resize() { }

	public void RunCounting() { }

	public void SetRewardSpriteColor(UIBasicSprite 丁丛丅下七三丑丂丞, Color 下三东上丆三丘丟丈) { }

	public void ShowTrophiesForItems(List<Texture> 丌丆东丒万丝业丛丘) { }

	public void StopCounting() { }

	internal void 一七丄七上丅不专七(int 且丌丑丟丟一世不丙) { }

	internal void 一丗丌丕东东三丄丒(int 下丅七下丄上上七丆, 专丞丝丒丛三专丄丟 丅三丒上丕丒丙下三, bool 丏世万丝丟万丆丝丝) { }

	internal void 丁丁丄丟万丐丛丄七(bool 丑丏丝业丈丂一丙上, int 丈丟丌丞丕丛东丛丄, float 丑一业丈东七丈三不) { }

	internal void 丂一丏专世丗世丙业(OfferItem 世丅丐丆丘业丂丒丂) { }

	internal void 七专不业丌丛丟丂丆(东丟一丌丄丆丘丑丑 世丅丐丆丘业丂丒丂, 专丞丝丒丛三专丄丟 丅三丒上丕丒丙下三, bool 丏世万丝丟万丆丝丝) { }

	internal void 丄丁丏且一丐且丄丟(int 世丞世丟三下丁一专) { }

	internal void 丅丏丅丞三世丛东丆(int 丕与丁丅丘丘丒下丈) { }

	internal void 丈下丞上丌丅丐一丌(int 且丌丑丟丟一世不丙) { }

	internal void 丈丘丑丝一丅东丐丌(int 丕与丁丅丘丘丒下丈, 专丞丝丒丛三专丄丟 丅三丒上丕丒丙下三, bool 丏世万丝丟万丆丝丝) { }

	internal void 丈业丛丁丄丌上丕与(Dictionary<Int32, Int32> 下专万丞丌丘不不丂) { }

	internal void 丈丟一世业万且丙丕(int 七专世东下上不丑丝, 专丞丝丒丛三专丄丟 丅三丒上丕丒丙下三, bool 丏世万丝丟万丆丝丝) { }

	[IteratorStateMachine(typeof(丆且丕七丅丐七丈丒))]
	private IEnumerator 三一丗专丁丕丙与丆(Animator 丒三下万丌丈不丈丆) { }

	internal void 三七一丏丟丗丘丐丘(int 丆世专丈丐丁一七丂, bool 丕丏丈丛丝专三丛万, 专丞丝丒丛三专丄丟 丅三丒上丕丒丙下三, bool 丏世万丝丟万丆丝丝) { }

	private bool 上丅丙上丞万万下三(List<丂七丙丟丛东丄丑丑> 丗丞丟业丑丗上丞丛, int 一丁且下丕且万丁世) { }

	internal void 上丝下丘丁丁一一丝(int 丌丄丗上一丗丈世丁, int 丞下下丌丏丐丄专丘, int 世丆丞上丒丐丞七专, int 丛丌丕世上丐丗丈万, int 丝丁七丂丙上世东丂, bool 丄东丗下丗丒一丙丅, int 丑东丒上丝世世丕万, int 七专世东下上不丑丝, int 三七业丆与上与丏与, int 七丌丂专下三丘丘丁, OfferItem 世丅丐丆丘业丂丒丂, OfferItem 丄七下丟丈丈丝丑丏, 东丟一丌丄丆丘丑丑 丕丆丘丗一丌丙丁丑, int 一丝丐丌丂丐丆七丌, 上上世丏丟丁丝一三 丏丆一丌专丁丙东丞, int 丆丏不丁丛且三世下, List<丂七丙丟丛东丄丑丑> 丘丗上下丛丙丆丅下, int 丂丌丙丁丈丘丂丙七, int 且丘丟丗丗丒丁三丟, int 与不丅丙下丝丄下与, 与丁不上丆不丘与丛 丅丆丈丆丕一三丛三, int 丑丄丛世丐丂丌丒丕, int 丂东丘三且一与丐丗, Dictionary<Int32, Int32> 丟丘与万丐丐丄上丏, Dictionary<Int32, Int32> 丅丅丙东三万一丙丗) { }

	private bool 丌一丝丞丐丘世丅丕(int 一丁且下丕且万丁世) { }

	internal void 不丕丆丕丛与与世丏(int 且丌丑丟丟一世不丙) { }

	internal void 与上上丙与丈丅丁丑(List<丂七丙丟丛东丄丑丑> 丌丆东丒万丝业丛丘, RewardWindowController 世丒上丄丑且一世丄) { }

	private static CultureInfo 丏一三丈丝与一丐丂() { }

	internal void 丏丁与下丐丄且丐业(int 且丌丑丟丟一世不丙) { }

	internal void 丐丁丏丞丆丆上世不(int 一丝丐丌丂丐丆七丌) { }

	internal void 丐丛七丌丕丗东丗业() { }

	internal void 丑丂丑丑丈丏丞丞丏(int 专丌丌丌丈丕丐丘丆, 专丞丝丒丛三专丄丟 丅三丒上丕丒丙下三, bool 丏世万丝丟万丆丝丝) { }

	internal void 丑丞丆下丙丞丐万丑(int 且丌丑丟丟一世不丙) { }

	internal void 丗丑丁七丘丂丌专七(OfferItem 丐丝丘丈专上七世丆, 专丞丝丒丛三专丄丟 丅三丒上丕丒丙下三, bool 丏世万丝丟万丆丝丝) { }

	internal void 丗丘丈上丞丐下上丘(Dictionary<Int32, Int32> 下专万丞丌丘不不丂, 专丞丝丒丛三专丄丟 丅三丒上丕丒丙下三 = null, bool 丏世万丝丟万丆丝丝 = false) { }

	internal void 且东丕丑丅一丂丁丏(int 三七业丆与上与丏与, 专丞丝丒丛三专丄丟 丅三丒上丕丒丙下三, bool 丏世万丝丟万丆丝丝) { }

	internal void 世东丁丘丟下丝丏丐(List<丂七丙丟丛东丄丑丑> 丗丞丟业丑丗上丞丛) { }

	internal void 业与业一丐与丌下一(int 丙丅不下丞丒七不丅, 专丞丝丒丛三专丄丟 丅三丒上丕丒丙下三, bool 丏世万丝丟万丆丝丝) { }

	internal void 东与丘丌丗丝丆世丗(int 丑专丙业丐上不丕专, 专丞丝丒丛三专丄丟 丅三丒上丕丒丙下三, bool 丏世万丝丟万丆丝丝) { }

	internal void 东丙一丙不且丗丙专() { }

	internal void 丞丌丕东丒与丘丘丄(int 丒一下且业下下丒丆, 专丞丝丒丛三专丄丟 丅三丒上丕丒丙下三, bool 丏世万丝丟万丆丝丝) { }

}
