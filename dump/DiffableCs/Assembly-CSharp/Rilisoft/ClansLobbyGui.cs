namespace Rilisoft;

public class ClansLobbyGui : PGBehaviour
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<GameObject, Boolean> <>9__115_0; //Field offset: 0x8
		public static Action <>9__117_0; //Field offset: 0x10
		public static Func<丒三丒丄丞与丞丕三, Int32> <>9__148_1; //Field offset: 0x18
		public static Func<丒三丒丄丞与丞丕三, Int32> <>9__148_2; //Field offset: 0x20
		public static Func<丒三丒丄丞与丞丕三, Int32> <>9__148_3; //Field offset: 0x28
		public static Func<丒三丒丄丞与丞丕三, Int32> <>9__148_4; //Field offset: 0x30
		public static Func<丒三丒丄丞与丞丕三, Boolean> <>9__148_0; //Field offset: 0x38
		public static Func<String, Boolean> <>9__157_0; //Field offset: 0x40

		private static <>c() { }

		public <>c() { }

		internal void 丄下丒上三不丂且丂() { }

		internal int 丄丛丘下丕专丛丟丁(丒三丒丄丞与丞丕三 x) { }

		internal int 与三丄丒不丙丒丄一(丒三丒丄丞与丞丕三 x) { }

		internal int 与上丕丂东七丝丂丙(丒三丒丄丞与丞丕三 x) { }

		internal bool 专丏世丘万丞丄下丌(string x) { }

		internal bool 丗丙专业丙万万丙丄(GameObject desc) { }

		internal bool 世上丅七上丅与与丕(丒三丒丄丞与丞丕三 x) { }

		internal int 业丆丂与一丗与丌专(丒三丒丄丞与丞丕三 x) { }

	}

	[CompilerGenerated]
	private sealed class 丁丝丝丗丁丒丟业丒 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18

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
		public 丁丝丝丗丁丒丟业丒(int <>1__state) { }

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
	private sealed class 世专丐丁且与丂丅不
	{
		public 丝丈三七丈上一上丂 clan; //Field offset: 0x10

		public 世专丐丁且与丂丅不() { }

		internal void 丁丄丙丞专丟与丑丈(UITexture x) { }

	}

	public enum 业丏丝一丄东三丗丛 : int
	{
		None = -1,
		WarScores = 0,
		Details = 1,
		Gems = 2,
		RankExperience = 3,
	}

	[CompilerGenerated]
	private sealed class 丟丅丙与丁七且万丟 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public ClansLobbyGui <>4__this; //Field offset: 0x20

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
		public 丟丅丙与丁七且万丟(int <>1__state) { }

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
	private sealed class 丟丒与丒丕丅丄丅丌
	{
		public Action backHandler; //Field offset: 0x10
		public ClansLobbyGui <>4__this; //Field offset: 0x18

		public 丟丒与丒丕丅丄丅丌() { }

		internal void 丑业丁丂下丘丁业丁() { }

	}

	internal const 业丏丝一丄东三丗丛 丕丑丅东丅三丂丁丙; //Field offset: 0x0
	internal static DateTime 东丈丅业丏丐丒世丈; //Field offset: 0x0
	internal static bool 丁丑三上东丌丄业丈; //Field offset: 0x8
	[CompilerGenerated]
	private static ClansLobbyGui <专业东丑丐丘丈丞丟>k__BackingField; //Field offset: 0x10
	private IDisposable 世丅丘丁丗三丗丄丗; //Field offset: 0x50
	[SerializeField]
	private GameObject _smilesBanner; //Field offset: 0x58
	[SerializeField]
	private GameObject _bankHolder; //Field offset: 0x60
	[SerializeField]
	private Transform[] _bottomButtons; //Field offset: 0x68
	private 世丟七丐丕上专万丘<MonoBehaviour> 与丂丆世丄丝丕丗丛; //Field offset: 0x70
	private bool 丕丙丈丞丙丗丛丟丌; //Field offset: 0x78
	private bool 一丅一万七丘丘三下; //Field offset: 0x79
	private bool 丆丝丕下三丒丑下与; //Field offset: 0x7A
	private 业丏丝一丄东三丗丛 丗丛丒丞丟专丄且下; //Field offset: 0x7C
	[SerializeField]
	private GameObject _mainView; //Field offset: 0x80
	[SerializeField]
	private GameObject _newItemsNotifier; //Field offset: 0x88
	[SerializeField]
	private GameObject _serverAwaiter; //Field offset: 0x90
	[SerializeField]
	private Transform[] _separatorsButtons; //Field offset: 0x98
	[SerializeField]
	private GameObject siegeParty; //Field offset: 0xA0
	[SerializeField]
	private UITexture divisionTexture; //Field offset: 0xA8
	[SerializeField]
	private GameObject fewWarScoresContainer; //Field offset: 0xB0
	[SerializeField]
	private GameObject promotingContainer; //Field offset: 0xB8
	[SerializeField]
	private UITexture[] clanLogos; //Field offset: 0xC0
	[Header("Buttons")]
	[SerializeField]
	private UIButton btnEdit; //Field offset: 0xC8
	[SerializeField]
	private UIButton btnFort; //Field offset: 0xD0
	[SerializeField]
	private UIButton btnMyClan; //Field offset: 0xD8
	[SerializeField]
	private UIButton btnChat; //Field offset: 0xE0
	[SerializeField]
	private GameObject btnRequetsGO; //Field offset: 0xE8
	[Space(10)]
	private ConnectionControl 丑三丄三丘与丗世业; //Field offset: 0xF0
	private GameObject 业丗丌下丛一丝丑丝; //Field offset: 0xF8
	private DialogWindowController 丌丄丁业丄且业下业; //Field offset: 0x100
	private DialogWindowController 东丟丌丘丈丙与上丐; //Field offset: 0x108
	[SerializeField]
	private UILabel labelOnline; //Field offset: 0x110
	[SerializeField]
	private UILabel timeLeftLabel; //Field offset: 0x118
	[SerializeField]
	private UILabel clanCapacityLabel; //Field offset: 0x120
	[SerializeField]
	private UILabel leaderMessageLabel; //Field offset: 0x128
	[SerializeField]
	private UILabel[] clanNameLabel; //Field offset: 0x130
	public AudioClip craftButtonSound; //Field offset: 0x138
	public AudioClip findButtonSound; //Field offset: 0x140
	public AudioClip leadersButtonSound; //Field offset: 0x148
	public AudioClip siegeButtonSound; //Field offset: 0x150
	public AudioClip storageButtonSound; //Field offset: 0x158
	[SerializeField]
	private UIButton medalButton; //Field offset: 0x160
	[SerializeField]
	private UIButton[] logoButtons; //Field offset: 0x168
	[SerializeField]
	private TimerUI timerUntilWarEnd; //Field offset: 0x170
	[SerializeField]
	private UIInput leaderMessageInput; //Field offset: 0x178
	[Header("Members scroll block")]
	[SerializeField]
	private ClansLobbyMemberView lobbyMemberViewPrefab; //Field offset: 0x180
	[SerializeField]
	private GameObject _membersGrid; //Field offset: 0x188
	[SerializeField]
	private GameObject _membersScroll; //Field offset: 0x190
	[SerializeField]
	private ClanMembersHeaderView _headerView; //Field offset: 0x198
	[Header("ClanWar")]
	[SerializeField]
	private GameObject _clanWarPendingContainer; //Field offset: 0x1A0
	[SerializeField]
	private GameObject _clanWarOffContainer; //Field offset: 0x1A8
	[SerializeField]
	private GameObject _clanWarContainer; //Field offset: 0x1B0
	[SerializeField]
	private GameObject _clanWarRegCloseButton; //Field offset: 0x1B8
	[SerializeField]
	private GameObject _clanWarNewVersionWorkInProgressButton; //Field offset: 0x1C0
	[SerializeField]
	private GameObject _clanWarNewVersionAvailablePleaseUpdateButton; //Field offset: 0x1C8
	[SerializeField]
	private TimerUI _clanWarRegCloseButtonTimer; //Field offset: 0x1D0
	[SerializeField]
	private GameObject _clanWarRegButton; //Field offset: 0x1D8
	[SerializeField]
	private TimerUI _clanWarRegButtonTimer; //Field offset: 0x1E0
	[SerializeField]
	private GameObject _clanWarRegisteredButton; //Field offset: 0x1E8
	[SerializeField]
	private TimerUI _clanWarRegisteredButtonTimer; //Field offset: 0x1F0
	[SerializeField]
	private GameObject _clanWarWaitingOpponents; //Field offset: 0x1F8
	[SerializeField]
	private GameObject _clanWarEndedByTime; //Field offset: 0x200
	[SerializeField]
	private GameObject _clanWarOpenButton; //Field offset: 0x208
	[SerializeField]
	private GameObject _noClanWar; //Field offset: 0x210
	[SerializeField]
	private GameObject _clanWarDevToggleRegSettings; //Field offset: 0x218
	[SerializeField]
	private GameObject _clanWarDevMarkRegSettings; //Field offset: 0x220
	[SerializeField]
	private GameObject _devPanelSettings; //Field offset: 0x228
	[SerializeField]
	private UILabel _clanWarRegLabel; //Field offset: 0x230
	[SerializeField]
	private ClanWarWindowRegDone _clanWarWindowRegDone; //Field offset: 0x238
	[SerializeField]
	private ClanWarRegistration _buyClanWarReg; //Field offset: 0x240
	[SerializeField]
	private ClanWarWindowRegError _smallClanForClanWarReg; //Field offset: 0x248
	[SerializeField]
	private ClanWarWindowRegError _clanWarWindowRegError; //Field offset: 0x250
	[SerializeField]
	private ClanWarV2StartView _clanWarV2StartView; //Field offset: 0x258
	[SerializeField]
	private GameObject craftBtnNotifContainer; //Field offset: 0x260
	[SerializeField]
	private UILabel craftBtnNotifLabel; //Field offset: 0x268
	[SerializeField]
	private GameObject craftFortBtnNotifContainer; //Field offset: 0x270
	[SerializeField]
	private UILabel craftFortBtnNotifLabel; //Field offset: 0x278
	[SerializeField]
	private GameObject craftTankBtnNotifContainer; //Field offset: 0x280
	[SerializeField]
	private UILabel craftTankBtnNotifLabel; //Field offset: 0x288
	[SerializeField]
	private GameObject _newClanСraftWeaponAndGadgetContainer; //Field offset: 0x290
	[SerializeField]
	private UILabel _newClanСraftWeaponAndGadgetCountLabel; //Field offset: 0x298
	[SerializeField]
	private ClanAnnouncementBanner _clanAnnouncementBanner; //Field offset: 0x2A0
	[SerializeField]
	internal GoblinAutoCollectorUi GoblinAutoCollectorUi; //Field offset: 0x2A8
	private GameObject 与上丘丁丏丆丈专丞; //Field offset: 0x2B0
	private GameObject 上丟丅丗丑丑丂业丗; //Field offset: 0x2B8
	private GameObject 且丗丅丁丏丄一丌丈; //Field offset: 0x2C0
	private GameObject 世丆丌丌丆上且丏丕; //Field offset: 0x2C8
	private GameObject 专丒丄丗三丟且专丝; //Field offset: 0x2D0
	private GameObject 且丙丝下与丄丆丕丕; //Field offset: 0x2D8
	private Coroutine 丘丗丂丒丛丞且丝三; //Field offset: 0x2E0
	private Coroutine 三丁七万三丌丑丄丛; //Field offset: 0x2E8
	public GameObject selectBuilderUI; //Field offset: 0x2F0
	public Transform clanWarInfoHolder; //Field offset: 0x2F8

	public bool 丁丙丈丑三丈三业丕
	{
		 get { } //Length: 30
	}

	public static bool 七丁丌丟丌丕七东丈
	{
		 get { } //Length: 3
	}

	internal static ClansLobbyGui 丒丘丆丒丟丕万东东
	{
		[CompilerGenerated]
		internal get { } //Length: 55
		[CompilerGenerated]
		private set { } //Length: 86
	}

	internal static bool 业丌东且丝上丄丘丌
	{
		internal get { } //Length: 204
	}

	internal static bool 丝一丅丌丅丕丝丆三
	{
		internal get { } //Length: 248
	}

	internal static bool 丝丂三丄七丕丑丆丏
	{
		internal get { } //Length: 207
	}

	private ClansLobbyGui() { }

	private void Awake() { }

	public void BackFromSquad() { }

	public void CreateClanSquad(一丌丑丌丁丂一丘丝 丅专丛世丅丛丛丁三) { }

	public void CreateClanSquadReturn() { }

	public static bool get_OpenChestProcessing() { }

	public bool get_showConnectLoading() { }

	public void HandleOnChestClicked() { }

	public void HandleOnClanWarClicked(object 丂且一丙丅丄丆丕下, EventArgs 三丆专丒丆丙丗丕上) { }

	public void HandleOnClanWarTestModeClicked(object 丂且一丙丅丄丆丕下, EventArgs 三丆专丒丆丙丗丕上) { }

	public void HandleOnEditClicked(object 丂且一丙丅丄丆丕下, EventArgs 三丆专丒丆丙丗丕上) { }

	public void HandleOnFortClicked(object 丂且一丙丅丄丆丕下, EventArgs 三丆专丒丆丙丗丕上) { }

	public void HandleOnMyClanClicked(object 丂且一丙丅丄丆丕下, EventArgs 三丆专丒丆丙丗丕上) { }

	public void HandleOnSiegeClicked(object 丂且一丙丅丄丆丕下, EventArgs 三丆专丒丆丙丗丕上) { }

	private void OnDestroy() { }

	private void OnDisable() { }

	private void OnEnable() { }

	public bool OpenClanWar() { }

	public void ShowLeaders() { }

	private void Start() { }

	public void U_AddClanRank() { }

	public void U_AddClick() { }

	public void U_BackRequest() { }

	public void U_ClanWarRegisteredButton() { }

	public void U_CloseBuilders() { }

	public void U_FindClick() { }

	public void U_HandleArmory() { }

	public void U_HandleClanStore() { }

	public void U_HandleRewardInfo() { }

	public void U_HideDevPanel() { }

	public void U_OpenBuilders() { }

	public void U_OpenClanWars() { }

	public void U_OpenFortBuilder() { }

	public void U_OpenTankBuilder() { }

	public void U_RegistrationInClanWar() { }

	public void U_ResetClanRank() { }

	public void U_SelectNextMembersHeader() { }

	public void U_SelectPreviousMembersHeader() { }

	public void U_SendLeaderMessageToServer(UIInput 丁丌万丑丁且三丁丒) { }

	public void U_ShowClanWarInfo() { }

	public void U_ShowDevPanel() { }

	public void U_ToggleClanWarRegSettings() { }

	public void U_WarNewVersionAvailable() { }

	public void U_WarregClose() { }

	public void U_WarWorkInProgress() { }

	private void Update() { }

	public void UpdateMembersScroll() { }

	internal void 一丒且丆丛丙七丄万() { }

	private void 丁丕与丗三丛丆三且() { }

	private void 丁丕与丗三丛丆三且(丝丈三七丈上一上丂 一丘世丑丟专七不一) { }

	[CompilerGenerated]
	private void 丁东丏丂且业丁丂丝() { }

	private void 丂万业丂东世业下东() { }

	private void 七七丘东上下丄丟丞(丑丂丙业专丞丂丞且 业丙丗丌不不东一丏) { }

	internal static bool 七丟丕不丑专丆丑丛() { }

	private void 丄丆丐丘丅且丛丆上(int 与丗丏丑专七丁一业) { }

	[CompilerGenerated]
	private void 丅丑丐丐丈丂业丙丙() { }

	private void 万下丏世专丕丈丛一(Dictionary<String, Object> 丛丗一七下业上丄丞, Dictionary<Object, Object> 业七丟丛丏丞专丒丂, List<Byte[]> 世万丄丟东丐丘丂丙) { }

	internal static void 万下丙丂丂丑丕丐丒() { }

	private void 万业东一丌一东丙丗() { }

	private void 丈丟业丝丏三丏七丂(object 丂且一丙丅丄丆丕下, EventArgs 三丆专丒丆丙丗丕上) { }

	[CompilerGenerated]
	private void 三丕下丂丑丄专丗丝(UIButton 丈丞丗丞丞丂世丆丒) { }

	private void 三丘业丅万丞丏丛丝(string 且丄丐丄丒丌东丙万) { }

	private void 三丙丝丈上丏丁丕一() { }

	private void 丌三一七三不丘丈七() { }

	[CompilerGenerated]
	private void 不丞丂万丁丗且不丂() { }

	[CompilerGenerated]
	private void 与丕世专与丁丙三与() { }

	internal void 丏丑丕万丐东丅丞不() { }

	[CompilerGenerated]
	internal static ClansLobbyGui 丑下与丕一丈丅丁丛() { }

	private void 丑丗与下不丌与三万() { }

	internal void 丑且丂丆万世世丄丅() { }

	private void 丑丘上专上万丟丆丛() { }

	private void 丑丟丁丕丟丂三丛丏() { }

	private void 丒东万丝丞丟丑世丗() { }

	internal void 丒东丐下丂东丕与丒(丝丈三七丈上一上丂 万丐丟一丟丅东丏丁) { }

	internal static void 专丌丒丟丁专一专七() { }

	[IteratorStateMachine(typeof(丟丅丙与丁七且万丟))]
	private IEnumerator 专丕且丒上丂七世上() { }

	internal static bool 丗丁与世七丆丕丒不() { }

	private void 丗上专丝丈专七丟丘(ClansLobbyMemberView 世丅丐丆丘业丂丒丂) { }

	private void 丗丑业丗丕丛丁丆丛() { }

	[CompilerGenerated]
	private static void 丗丕丑丞丒世丁丕三(ClansLobbyGui 丞丟丟上七丗不下丐) { }

	private void 且丄丈上丏丑世丆三(GameObject 上且不丌万丒丛一丆, int 丁三丗丆丄业丏丅丗, int 下丑丈丄丒丈丁丌三) { }

	private void 且丘丞丌丏丝丄丂丐(丁一丄丛丂上丈丅丝 丌丗与丈丂下丂丛七) { }

	[IteratorStateMachine(typeof(丁丝丝丗丁丒丟业丒))]
	private IEnumerator 世七丁丌丘丘丙丝丛() { }

	internal static void 世上丕三丆三丌丙不() { }

	private void 世丞专丑与丐丅万丌() { }

	[CompilerGenerated]
	private MonoBehaviour 丘专丒东丂丈丝丅丈() { }

	private void 丘丟丏万丄与丁丁丝() { }

	private void 丙东万上一丑丄丕丁(丝丈三七丈上一上丂 一丘世丑丟专七不一) { }

	internal void 业丈不与丗七丟不丁() { }

	private void 东万丕丝丑丌丝丁专() { }

	private void 东丈世丐丐万下丑丞() { }

	private void 东不丞东丂不丄不丕() { }

	internal void 丝世丆一与丑下丂丒(业丏丝一丄东三丗丛 专万丁丌且丌万丟丘) { }

	internal static bool 丞下业下专丕丄上三() { }

	private void 丞丌丞一丞业丛丗不() { }

	[CompilerGenerated]
	private void 丞丏一东丒丏业丗丞() { }

	[CompilerGenerated]
	private void 丟丁丂与世三丆丅不() { }

	private void 丟业丐丕万丒丌丅业() { }

}
