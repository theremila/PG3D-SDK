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

		internal bool 丅三丒丑丐丗七丛三(ShardCounter counter) { }

		internal void 不一丅东丗丕丑丙丑(DetailsCounter x) { }

		internal TournamentReward 与丘与三丞丘丕丆不(TournamentController x) { }

		internal bool 专丆七不与专丒三且(ItemCounter go) { }

		internal void 丕专丁丒丐丝丐丗丛(ShardCounter x) { }

		internal void 丙丂丛下丌且丄丝丏(ItemCounter x) { }

		internal bool 丟丗丁三下丛与丌丁(DetailsCounter counter) { }

	}

	[CompilerGenerated]
	private sealed class 且丌丅丘丒丐丕丑丛 : IEnumerator<Object>, IEnumerator, IDisposable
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
		public 且丌丅丘丒丐丕丑丛(int <>1__state) { }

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

	private const string 不丕专万上七丕丌丆; //Field offset: 0x0
	private const string 丙七丂丂丟丄丒丈丙; //Field offset: 0x0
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
	private UIBasicSprite 丁丅且丟丝且丟东不; //Field offset: 0x108
	private UILabel[] 三丐丆下丏丁丌一业; //Field offset: 0x110
	private bool 丕上丏丛丐丙世丌丆; //Field offset: 0x118
	private bool 丗下丄丙丅丟丂专且; //Field offset: 0x119
	private bool 丗丙七丗丆丞丏丈上; //Field offset: 0x11A
	private bool 万丛丂世丙丅丛丈业; //Field offset: 0x11B
	private bool 丆一丐专上丞不丆世; //Field offset: 0x11C
	private bool 丑世下丗丟丁世不丆; //Field offset: 0x11D
	private bool 丑丘上丆七丄丈不丙; //Field offset: 0x11E
	private bool 下丟丝三业丒下万东; //Field offset: 0x11F
	private bool 丏丞丘丕丆丞丗丕万; //Field offset: 0x120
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
	private Dictionary<Int32, ShardCounter> 丆丕业专丐丂下丙丑; //Field offset: 0x180
	[Header("универсальный счетчик для деталей")]
	[SerializeField]
	private DetailsCounter _templateEventDetailsReward; //Field offset: 0x188
	private Dictionary<Int32, DetailsCounter> 丛且专业丈不不丑上; //Field offset: 0x190
	[Header("универсальный счетчик для предметов")]
	[SerializeField]
	private ItemCounter _itemCounterExample; //Field offset: 0x198
	[CanBeNull]
	private Dictionary<Int32, ItemCounter> 丌且七万丁丅下专不; //Field offset: 0x1A0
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
	private bool 丕丙且丒丝下且专丕; //Field offset: 0x288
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

	public UIBasicSprite 丁丒丈丁丒不万丟丘
	{
		 get { } //Length: 5
	}

	public UIBasicSprite 丁丘丏七丙专丘丗丂
	{
		 get { } //Length: 8
	}

	public UIBasicSprite 丁丝业七丑丈东七丐
	{
		 get { } //Length: 8
	}

	public UIBasicSprite 七一丐丟下专丟丙一
	{
		 get { } //Length: 8
	}

	public UIBasicSprite 七丂业丄丛丛七丈丞
	{
		 get { } //Length: 5
	}

	public GameObject 丄丛丏专丒丌万丘丟
	{
		 get { } //Length: 8
	}

	public UIBasicSprite 丅世下丅丗丐万七业
	{
		 get { } //Length: 8
	}

	public UIBasicSprite 丈丂下丘七且且与东
	{
		 get { } //Length: 8
	}

	public UIBasicSprite 丈专下丗丆专丏三世
	{
		 get { } //Length: 8
	}

	public UIBasicSprite 三业丁丘丈丄丙丒不
	{
		 get { } //Length: 119
	}

	public UIBasicSprite 三业上与丆丕丂丕丂
	{
		 get { } //Length: 5
	}

	private static CultureInfo 上丕且丑丗丄丈丒丘
	{
		private get { } //Length: 64
	}

	public UIBasicSprite 上丘丟东丗下丆丂丕
	{
		 get { } //Length: 8
	}

	public GameObject 下丁丞丟且一且丅一
	{
		 get { } //Length: 8
	}

	public UIBasicSprite 丌丏东三丗丟丗丐丙
	{
		 get { } //Length: 5
	}

	public UIBasicSprite 丌丞下与三丟丟东上
	{
		 get { } //Length: 8
	}

	public UIBasicSprite 不丂七七丑丑丁一丞
	{
		 get { } //Length: 119
	}

	public UIBasicSprite 不丛丝丒丐七不丏丝
	{
		 get { } //Length: 119
	}

	public UIBasicSprite 不丟丄三丞丑丛丏丘
	{
		 get { } //Length: 8
	}

	public GameObject 丏丁丐业下丈丁丁不
	{
		 get { } //Length: 8
	}

	public UIBasicSprite 丐丈万专丒不不丂一
	{
		 get { } //Length: 5
	}

	public Transform 丑丝丛且丕丏东七丌
	{
		 get { } //Length: 8
	}

	public UIBasicSprite 丒丑丕不丗上不丞丛
	{
		 get { } //Length: 8
	}

	public UIBasicSprite 专一业丙丒丒丛丞丂
	{
		 get { } //Length: 5
	}

	public UIBasicSprite 丘一专三东业丕不丑
	{
		 get { } //Length: 8
	}

	public Transform 丘丈丕丂丙与丞丘丛
	{
		 get { } //Length: 8
	}

	public Transform 丙丒三下七下且三丈
	{
		 get { } //Length: 8
	}

	public UIBasicSprite 业下丅丙世丟世七丆
	{
		 get { } //Length: 8
	}

	public UIBasicSprite[] 业丝丕万丝丘丑东丅
	{
		 get { } //Length: 394
	}

	public GameObject 东不丅东丐丏专丌丒
	{
		 get { } //Length: 8
	}

	public UIBasicSprite 丟丗不丕不丆丒丙丗
	{
		 get { } //Length: 8
	}

	public RewardWindowView() { }

	public bool AnyRewardIsActive() { }

	public void DisableRewardAnimations() { }

	public void DisableRewards() { }

	public void DisableTrophies() { }

	public bool EnableRewardAnimationForType(丝上万一丞丈丁丑且 丐丄丈业丆七丆不丕) { }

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

	public GameObject GetRewardFrameForType(丝上万一丞丈丁丑且 丐丄丈业丆七丆不丕) { }

	public bool IsCounting() { }

	public void ResetFlags() { }

	public void Resize() { }

	public void RunCounting() { }

	public void SetRewardSpriteColor(UIBasicSprite 专下丌与丆丞丛世丗, Color 丘东专丑七丗丌业世) { }

	public void ShowTrophiesForItems(List<Texture> 与万丒东东丗丕下丑) { }

	public void StopCounting() { }

	internal void 丁丑丐七丛丞丅不下(int 万丘丒丑丒丙一且丞, 丗七万丒丗丁万上万 丐丅上丞丈三且专丘, bool 业丙丙丏丙万世丂丏) { }

	internal void 丁丘万丕不丕丝丘丛(OfferItem 万丙且丕丑丛丕下下) { }

	internal void 丁丟丁上丟且丑丕丐(int 丅丁丆万业丛三丌不, 丗七万丒丗丁万上万 丐丅上丞丈三且专丘, bool 业丙丙丏丙万世丂丏) { }

	internal void 丂丑丈世丒丐丌一不(int 丑丅不专丞丂丏丗东, 丗七万丒丗丁万上万 丐丅上丞丈三且专丘, bool 业丙丙丏丙万世丂丏) { }

	internal void 丄与一丝丒丕丅三丏(int 丗丟世下不不丂丄丁) { }

	internal void 丆丘专世且且丝丒下(int 东下丒丆与丏东丝世) { }

	internal void 万丂世上丄丗丅世丘(int 丟丐丁丄三下业丞三, int 丝丅与丆一与不丈丗, int 丕丟丙丆丌丆丟丐丂, int 下且与万丗丄丄丕丁, int 下东丄三丂一丑丐上, bool 与万丞丘丁丕丏丐丁, int 丂丄丆丕且丑七下丐, int 丛专丂丅与丈丑丛丏, int 万丘丒丑丒丙一且丞, int 丁丟丛丆丑丙丂丗丗, OfferItem 万丙且丕丑丛丕下下, OfferItem 不丙上丐下丕丆上丘, 万三业丕世丏丅专丛 上一丄丕丟专丕世丗, int 东下丒丆与丏东丝世, 丙丁丁丗丌丗丁丘丝 丑且丁世丙下七丏丝, int 丟丄丈丝丈丂丂三三, List<上丕丂业丈丐七丆上> 丘东丏丛业专丛丕丒, int 丟丁丟丏世万世丂丆, int 一三丟业丛七丌且丆, int 三七丒丝丈世丛丛丘, 丟下丏丌丅丆与丈专 丐且丏丐丗丈丐丄丟, int 丞丆丘东丛丁七一丕, int 丙专丛丆与下丂三不, Dictionary<Int32, Int32> 业专丘丝丄丙丟世丆, Dictionary<Int32, Int32> 丞丛与丁上丐丛专丛) { }

	internal void 万不上七丆丗丝丆丂(int 专万丂上一世且下丙, 丗七万丒丗丁万上万 丐丅上丞丈三且专丘, bool 业丙丙丏丙万世丂丏) { }

	internal void 万世七专丄丌丄七丂(万三业丕世丏丅专丛 万丙且丕丑丛丕下下, 丗七万丒丗丁万上万 丐丅上丞丈三且专丘, bool 业丙丙丏丙万世丂丏) { }

	internal void 丈一丛七且丏丐丝丌(int 丅丙丙一专丆丐业一, bool 业三丆丁丟丝丗丆与, 丗七万丒丗丁万上万 丐丅上丞丈三且专丘, bool 业丙丙丏丙万世丂丏) { }

	internal void 丈不东丟丄丝丅丄不(int 丗丟世下不不丂丄丁) { }

	internal void 丈丞不七丈七丏业与(int 丙丕丁丟东丅丛丕丅, 丗七万丒丗丁万上万 丐丅上丞丈三且专丘, bool 业丙丙丏丙万世丂丏) { }

	internal void 三且下专丅上丕上丑(List<上丕丂业丈丐七丆上> 丗下一东丒丟丙七东) { }

	internal void 三丕一丈与丐丑东丞(bool 三丂丆丐丌丛东丆与, int 丈丞上万丈丁东专丐, float 丒与丕丆丝与下丘丂) { }

	internal void 上专与丁丌丈丅丝丈(int 丗丟世下不不丂丄丁) { }

	internal void 上专丏三七丞七上世(Dictionary<Int32, Int32> 丗丂下丐东下一三丅, 丗七万丒丗丁万上万 丐丅上丞丈三且专丘 = null, bool 业丙丙丏丙万世丂丏 = false) { }

	internal void 上专东丗丂丘丁丅丟(int 丑丒业业不世不丑上, 丗七万丒丗丁万上万 丐丅上丞丈三且专丘, bool 业丙丙丏丙万世丂丏) { }

	[IteratorStateMachine(typeof(且丌丅丘丒丐丕丑丛))]
	private IEnumerator 下东丁上与丅业下业(Animator 专丂丁丞丙世丘丈三) { }

	internal void 丌丏丝且丑丞万丈下(int 丗丟世下不不丂丄丁) { }

	internal void 不丆一丄丆丁丞万一(Dictionary<Int32, Int32> 丗丂下丐东下一三丅) { }

	private bool 不丗丗丁与东专丙东(int 丅世丄下丄丂丐下丝) { }

	internal void 与万丌丄专丑丛且丅(OfferItem 丛丐丑丗专丛丂丝不, 丗七万丒丗丁万上万 丐丅上丞丈三且专丘, bool 业丙丙丏丙万世丂丏) { }

	internal void 与上七万专七且丗与(int 丅丁丆万业丛三丌不) { }

	internal void 与东丙丗丒丆丈不丈() { }

	internal void 丏三丏丑一与丝不丞(List<上丕丂业丈丐七丆上> 与万丒东东丗丕下丑, RewardWindowController 上丏丟世世丒丝丞丈) { }

	internal void 丑丟与一丒不丛七丂(int 丛专丂丅与丈丑丛丏, 丗七万丒丗丁万上万 丐丅上丞丈三且专丘, bool 业丙丙丏丙万世丂丏) { }

	private bool 专丙且且上业业丈丑(List<上丕丂业丈丐七丆上> 丗下一东丒丟丙七东, int 丅世丄下丄丂丐下丝) { }

	internal void 且丞丘且专丐一丗专(int 丝不与丌与一丞丛丐, 丗七万丒丗丁万上万 丐丅上丞丈三且专丘, bool 业丙丙丏丙万世丂丏) { }

	internal void 丙丕丂丌丕丙丄东丝(int 丁一下且一丐丏丗丌) { }

	private static CultureInfo 业丛三业丅三下丞业() { }

	internal void 丟丁丗丅不上与丌丄() { }

	internal void 丟丆丐丘丛丛丟丞上(int 丗丟世下不不丂丄丁) { }

}
