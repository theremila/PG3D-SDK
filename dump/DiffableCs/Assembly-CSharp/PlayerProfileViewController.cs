//Type is in global namespace

internal sealed class PlayerProfileViewController : PGBehaviour, 丂下丌万丆下七下且, 丙且丐不丙丐专世丐, 三一丈七东丆丙丟丞
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<String, String> <>9__157_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal void 丁专丒不专且与丛丆() { }

		internal void 丂丐丗万三丙东丘丑(bool <p0>) { }

		internal void 七丄丝与丐丙七业丏() { }

		internal void 丅丗丝丑业丆丅三丝(string <p0>) { }

		internal void 上丐万丛丐丐专丛丒() { }

		internal void 下丝丁世业与丙下丒() { }

		internal string 不三万不丕丅丗万丙(string x) { }

		internal void 且丈一丂三丁不不上() { }

		internal void 丛丅东丌三且专丙丒() { }

		internal void 丝与一丞不丂业丈且(上丅丙丟三丅三上丂 <p0>) { }

		internal void 丞丂丕下丛丐丆丛上(int <p0>) { }

	}

	[CompilerGenerated]
	private sealed class 一丟丟丑丏丄丅专丄 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		private Texture2D <screenImage>5__2; //Field offset: 0x20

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
		public 一丟丟丑丏丄丅专丄(int <>1__state) { }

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
	private sealed class 丂丁东丗且丁丅丝丅
	{
		public Action backHandler; //Field offset: 0x10
		public string lastId; //Field offset: 0x18
		public 且丘丙不丘丝七丛业 lastWindowType; //Field offset: 0x20
		public Action<Boolean> OnCloseEventPrev; //Field offset: 0x28
		public PlayerProfileViewController <>4__this; //Field offset: 0x30

		public 丂丁东丗且丁丅丝丅() { }

		internal void 丒不东丗不三丆世不() { }

	}

	[CompilerGenerated]
	private sealed class 三丈上不丑三丒且丘 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public PlayerProfileViewController <>4__this; //Field offset: 0x20
		private Enumerator<String> <>7__wrap1; //Field offset: 0x28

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
		public 三丈上不丑三丒且丘(int <>1__state) { }

		private override bool MoveNext() { }

		[DebuggerHidden]
		private override object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

		[DebuggerHidden]
		private override object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private override void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private override void System.IDisposable.Dispose() { }

		private void 丛丘万业业七丗丙世() { }

	}

	[CompilerGenerated]
	private sealed class 三丏丑丟东丂丏丙七
	{
		public bool enabled; //Field offset: 0x10
		public PlayerProfileViewController <>4__this; //Field offset: 0x18

		public 三丏丑丟东丂丏丙七() { }

		internal void 丙丁丛丂下丅丅丗丕(UILabel l) { }

		internal void 丝丝丛丄世丝丒一丁(GameObject o) { }

	}

	private enum 下丁下丙丒丑丗三丈 : int
	{
		General = 0,
		Customization = 1,
		Stats = 2,
		History = 3,
		Achievements = 4,
		League = 5,
	}

	private enum 东丘万丒丏丌下丆丆 : int
	{
		level = 0,
		platform = 1,
		map = 2,
		clientVersion = 3,
		InChat = 4,
		None = 5,
		league = 6,
	}

	public static bool StateEnable; //Field offset: 0x0
	internal static Action<Int32> 业丌丕丆世世一丙且; //Field offset: 0x8
	internal static Action<String> 丄丅下丑专丈丐上丂; //Field offset: 0x10
	internal static Action 丏丒丄丑丆丌丑下丐; //Field offset: 0x18
	internal static Action 丛丙万丌万丏丏丙与; //Field offset: 0x20
	internal static Action 东专丑丝业丒丁丗下; //Field offset: 0x28
	internal static Action 丟万一丅与三丂万丐; //Field offset: 0x30
	internal static Action<Boolean> 一专且丕下丄丐丅丐; //Field offset: 0x38
	internal static Action 丏丟丗丌业丐三丄上; //Field offset: 0x40
	internal static Action<上丅丙丟三丅三上丂> 丑丌丛丑一丝万东丞; //Field offset: 0x48
	internal static Action 丌丞万丈丁丕丌丅且; //Field offset: 0x50
	internal static List<String> 丟东不丕丈丌丅丂丌; //Field offset: 0x58
	internal static PlayerProfileViewController 一丂丅东丞丏丏丟业; //Field offset: 0x60
	private static Vector3 与且万丐丝丂一一不; //Field offset: 0x68
	[SerializeField]
	private UIButton profileBack; //Field offset: 0x50
	[SerializeField]
	private Transform scalingObjectTransform; //Field offset: 0x58
	[SerializeField]
	private GameObject bgContFriendLink; //Field offset: 0x60
	[SerializeField]
	private GameObject customBgContFriendLink; //Field offset: 0x68
	[SerializeField]
	private Transform _parentOfCustomBackground; //Field offset: 0x70
	[SerializeField]
	private GameObject btnBackFriendLink; //Field offset: 0x78
	[SerializeField]
	private GameObject scalingObjectFriendLink; //Field offset: 0x80
	[SerializeField]
	private GameObject panelVisitFriendLink; //Field offset: 0x88
	[SerializeField]
	private UILabel[] nameLabelsFriendLink; //Field offset: 0x90
	[SerializeField]
	private UIButton likeLobbyFriendButton; //Field offset: 0x98
	[SerializeField]
	private UIButton dislikeLobbyFriendButton; //Field offset: 0xA0
	[SerializeField]
	private UILabel likesLobbyFriendCountLabel; //Field offset: 0xA8
	[SerializeField]
	private PlayerProfileTopTabController playerTopTabController; //Field offset: 0xB0
	[SerializeField]
	private PlayerProfileCharacterView playerCharacterView; //Field offset: 0xB8
	[SerializeField]
	private UILabel playerLevelSelectedLabel; //Field offset: 0xC0
	[SerializeField]
	private UILabel playerLevelUnselectedLabel; //Field offset: 0xC8
	[SerializeField]
	private PlayerProfileGeneralView playerGeneralView; //Field offset: 0xD0
	[SerializeField]
	private PlayerProfileStatsView playerStatsView; //Field offset: 0xD8
	[SerializeField]
	private PlayerProfileHistoryView playerHistoryView; //Field offset: 0xE0
	[SerializeField]
	private PlayerProfileLeagueView playerLeagueView; //Field offset: 0xE8
	[SerializeField]
	private GameObject pendingDataGameObject; //Field offset: 0xF0
	[SerializeField]
	private GameObject[] tabWindows; //Field offset: 0xF8
	[SerializeField]
	private Transform transformForInfoWindows; //Field offset: 0x100
	[SerializeField]
	private PlayerProfileCustomizationView _playerProfileCustomizationView; //Field offset: 0x108
	[SerializeField]
	private UIWidget widthUIWidget; //Field offset: 0x110
	[SerializeField]
	private int widthForWidget4x3; //Field offset: 0x118
	[SerializeField]
	private int widthForWidget16x9; //Field offset: 0x11C
	private bool 丞三丛万与专不下丘; //Field offset: 0x120
	private MatchHistoryItemView 丝万丛丕丕专丝丌丆; //Field offset: 0x128
	internal PlayerData 丑丟丆不丌丙丈下丙; //Field offset: 0x130
	private bool 不丁丒三与万丆丑专; //Field offset: 0x138
	private string 丗与丝东业专丞丝七; //Field offset: 0x140
	private GameObject 丌三与七下丑上丁业; //Field offset: 0x148
	private int 丑丑与东专与世丌东; //Field offset: 0x150
	private bool 丏丂业丒丒丈丅丑丐; //Field offset: 0x154
	private IDisposable 上与不一三丐上丆丟; //Field offset: 0x158
	private bool 与丑专东一丂丗丁万; //Field offset: 0x160
	private bool 上丂丅丏丛下丅且丅; //Field offset: 0x161
	private bool 不世丕丂专丂丄东丈; //Field offset: 0x162
	private float 一丁丞东丛万丛丂丄; //Field offset: 0x164
	private string 且三丒且业上下丘丕; //Field offset: 0x168
	private bool 下丗专丁丄丝丟丏三; //Field offset: 0x170
	private 业丞丅丙丐丆丐丄丟 下丏丆丐一丁丈与东; //Field offset: 0x174
	private int 丒业万东丈一世且丆; //Field offset: 0x178
	private string 上丒丝丅丁丌丐与万; //Field offset: 0x180
	private string 丟上七丘七丅万丐丝; //Field offset: 0x188
	private string 且专丘丈不丄专万丙; //Field offset: 0x190
	private bool 下不且丗世丈与丑业; //Field offset: 0x198
	private bool 专丝上丐三下且世丅; //Field offset: 0x199
	private bool 丙丈丐万万七丐不丝; //Field offset: 0x19A
	private bool 且与丛丈上丒专东丒; //Field offset: 0x19B
	[Header("Friend status:")]
	[SerializeField]
	private UILabel friendStatusLabel; //Field offset: 0x1A0
	[SerializeField]
	private WidgetLayout friendBtnWidgetLayout; //Field offset: 0x1A8
	[SerializeField]
	private UIButton friendJoinButton; //Field offset: 0x1B0
	[SerializeField]
	private UIButton friendChatButton; //Field offset: 0x1B8
	[SerializeField]
	private UIButton friendAddButton; //Field offset: 0x1C0
	[SerializeField]
	private UIButton friendReqSentButton; //Field offset: 0x1C8
	[SerializeField]
	private GameObject _friendCantJoinContainer; //Field offset: 0x1D0
	[SerializeField]
	private GameObject connectingPanel; //Field offset: 0x1D8
	public ConnectionControl connectionControl; //Field offset: 0x1E0
	[SerializeField]
	private GameObject _tabHistoryContainer; //Field offset: 0x1E8
	[SerializeField]
	private GameObject _tabAchievementsContainer; //Field offset: 0x1F0
	[SerializeField]
	private WidgetLayout _tabsWidgetLayout; //Field offset: 0x1F8
	private GameObject 业丗丌下丛一丝丑丝; //Field offset: 0x200
	[CompilerGenerated]
	private int <丟丟丏专丁上丗丛丙>k__BackingField; //Field offset: 0x208
	[CompilerGenerated]
	private int <下丆七东专七丌丅丐>k__BackingField; //Field offset: 0x20C
	private Action<Boolean> 上丁丞丘与丅七丕业; //Field offset: 0x210
	[CompilerGenerated]
	private 且丘丙不丘丝七丛业 <丏丄丘丙丆东上丂七>k__BackingField; //Field offset: 0x218
	private IDisposable 世丅丘丁丗三丗丄丗; //Field offset: 0x220
	private float 业下丛丟业一丂下丈; //Field offset: 0x228
	private Coroutine 丂丕丒丛丐不丟三且; //Field offset: 0x230
	public bool isSeeLobbyEnable; //Field offset: 0x238
	private Nullable<Vector3> 丁且七丟丄丌且丄丟; //Field offset: 0x23C
	private GameObject 三世丙万上专丈七丄; //Field offset: 0x250
	private Vector3 万丕丈丘丒丆丄一不; //Field offset: 0x258
	private IDisposable 七丗丘业业万上专丆; //Field offset: 0x268
	private bool 丌丕且丌一七丐丄丟; //Field offset: 0x270
	private string 丞万不丒上下不下丅; //Field offset: 0x278
	private Nullable<Vector3> 丁丕丏丕万专东丅丗; //Field offset: 0x280
	private Nullable<Vector3> 世七七丂三丌丒万丗; //Field offset: 0x290
	private Nullable<Vector3> 丘丅与丁不丟丗丝丘; //Field offset: 0x2A0
	private Quaternion 丐不且世不万业丙丌; //Field offset: 0x2B0
	private Quaternion 下丕东丞且丄丝丐丘; //Field offset: 0x2C0
	private Quaternion 业一丗世丌丏上丛世; //Field offset: 0x2D0
	private Transform 东丗丏万不业一丛丒; //Field offset: 0x2E0
	private List<String> 丘东世丙丐丕一丒业; //Field offset: 0x2E8
	private List<Object> 丄丙丌丗七丐与丈丞; //Field offset: 0x2F0
	internal bool 世丌东丁业下丒业丟; //Field offset: 0x2F8

	public override bool 七丆丐丂一业丁与上
	{
		 get { } //Length: 35
	}

	internal bool 丄丘丄丈一下专丕丕
	{
		internal get { } //Length: 35
	}

	internal string 丈丟丒丐丐丁世专丈
	{
		internal get { } //Length: 8
		private set { } //Length: 418
	}

	public int 不丟丑丝丅三东丙不
	{
		[CompilerGenerated]
		 get { } //Length: 7
		[CompilerGenerated]
		 set { } //Length: 7
	}

	public int 丐上东丏丏不丕且丒
	{
		[CompilerGenerated]
		 get { } //Length: 7
		[CompilerGenerated]
		 set { } //Length: 7
	}

	internal 且丘丙不丘丝七丛业 丒丒丗专三丑东上丅
	{
		[CompilerGenerated]
		internal get { } //Length: 7
		[CompilerGenerated]
		private set { } //Length: 7
	}

	internal static bool 丘上丐三丙东丝东且
	{
		internal get { } //Length: 96
	}

	private static PlayerProfileViewController() { }

	public PlayerProfileViewController() { }

	private void Awake() { }

	public void CallbackFriendAddRequest(bool 上三且七丆丌丐专东, bool 丏上丞万丞丟丗一丞) { }

	public void CallbackRequestDeleteFriend(bool 上三且七丆丌丐专东) { }

	public override bool get___InterfaceEnabled() { }

	[CompilerGenerated]
	public int get_LikesNumAdding() { }

	[CompilerGenerated]
	public int get_LikesNumFromServer() { }

	public override float GetDelayTurnOff() { }

	public void HandleBackSeeLobby() { }

	public void HandleDislikeClicked() { }

	public void HandleLikeClicked() { }

	public void HandleSeeLobby() { }

	public override void HideWindow() { }

	public void InviteClanRequestFail(int 丒丟专丞丆丏与下业) { }

	public void InviteClanRequestSuccess(string 丟下一东丒业丛丙丂) { }

	public override bool IsEnabledLobbyCamera() { }

	public override bool IsVisibleLobbyMenu() { }

	public void OnClickAddFriend() { }

	public void OnClickConnectToFriendRoom() { }

	public void OnClickGoToChatButton() { }

	public void OnClickRemoveFriend() { }

	private void OnDisable() { }

	private void OnEnable() { }

	[CompilerGenerated]
	public void set_LikesNumAdding(int 丞丟丟上七丗不下丐) { }

	[CompilerGenerated]
	public void set_LikesNumFromServer(int 丞丟丟上七丗不下丐) { }

	public override void ShowWindow() { }

	public override void TurnOff() { }

	public override void TurnOn() { }

	public void U_EditBackgroundClick() { }

	public void U_GoToGmhTournament() { }

	public void U_PortraitClick() { }

	private void Update() { }

	private void 一丙丆丛丂丞世业一() { }

	private float 丁丆丂三丐丂丄东与() { }

	private void 丁下丁丗丄下丟三丛(string 丞丘下三丗且七丄丏, bool 丗东不世丏丟丗丝丒) { }

	private void 丁丕丗丁丌丅丄三丈(业丞丅丙丐丆丐丄丟 丛丛丌丄丘丄丕三七) { }

	internal void 丁丙世丕丝丙东不下(三丁丏丈丙丗东丕丁 东上业丞丂丕一丕丌) { }

	private void 七丅丌丒丅丐东丞丗() { }

	internal static string 七与丛东东七丟上丘() { }

	private void 七丒丗七一丑三丁一(int 丞丟丟上七丗不下丐) { }

	private void 丄一下丙丆丂专丛丕(bool 丒丆丈丆三丐丆上丄 = true) { }

	[CompilerGenerated]
	private void 丅丂丏且丂丟丐丏丅(且丘丙不丘丝七丛业 丞丟丟上七丗不下丐) { }

	private void 丅七三世丐与丂丅丌() { }

	private void 丅与三丘丄世世丁专(int 丞丟丟上七丗不下丐) { }

	internal void 丆丁丘一丈与丁七丙(bool 丗丌丐一万丛专丙丈 = false) { }

	internal static string 丆丌丐七丈三且世丂() { }

	[CompilerGenerated]
	internal 且丘丙不丘丝七丛业 万与丛丌丑丛丌丘专() { }

	private void 丈丂丛上丄丌丛丈上(string 丟丝万丏丟丑丈丗业) { }

	private void 丈三丟丆七丝上丒丐(bool 丟且丂丑与丈七世下) { }

	private void 丈丏丘一业丘东丝下(object 丂且一丙丅丄丆丕下, 丁丒世丌丞丝三丟与 三丆专丒丆丙丗丕上) { }

	private void 上万丟丟上丌丐丙下(string 丞丘下三丗且七丄丏, bool 丒丄丂丑三万丁丁丂, int 丁万且丕丂丒丅专七) { }

	private void 上世丒且专丐且下丅(GameObject 不丌丕三丛丘万丙丐, bool 东丂下丁丕丆丄一丒) { }

	internal void 上业万丘丆业丑丝丝(string 丞丘下三丗且七丄丏, PlayerData 丙丄丄丏万丏丑业丘, int 丗丌丅丒七不专丈丆, 且丘丙不丘丝七丛业 专万丁丌且丌万丟丘, Action<Boolean> 世丐且三丕且丕丄丘 = null) { }

	private void 丌丄丂一丗丏丑东丆() { }

	private bool 丌丅与丞丄丑且丑丒(string 不丄丙万丒世丆丐七) { }

	internal void 不万专丘丁丑丝下丒() { }

	private void 不丈丌业三丆丏丏丁() { }

	private void 与专丗上丄不丑丈丗() { }

	internal bool 丏丘上世与丝且丄丟() { }

	private void 丑一一丞丟且丏丛丏() { }

	private void 丑丄丐一丐丞丂丛七() { }

	private void 丑三丙丙丛且且东丐() { }

	private void 丒丝丘丂丞不丆上丁() { }

	private void 丗万丅与丐丅丐丅不() { }

	private void 且丈世丐丌丆丘丗丌(string 七业丝丝专丏丝丒一) { }

	private void 且丘丈三丛丑世丌丙() { }

	internal static bool 且东与万丗丙丛丝业() { }

	private void 且丟丌丁万上业专一(Dictionary<String, String> 丈丌丟丌业丑丑世一) { }

	private void 世丛丐丅丕丁丑丐丛() { }

	private void 丘丁东七世上丂专丟(bool 东丌上丑东世一一专) { }

	private void 丘丏世丈三丄丝下丏(上丅丙丟三丅三上丂 丙丈三丆丑业丐丅不) { }

	private void 丙专上世丏丑丄丏不(string 丞丘下三丗且七丄丏) { }

	private void 丙丝且七业上丁丌万(string 丕丅专丒丗丘七丑三) { }

	[IteratorStateMachine(typeof(三丈上不丑三丒且丘))]
	private IEnumerator 业丄业东丑东且丞丗() { }

	private void 业丅丂丄丞丂一世丅(List<String> 与丌丟专东与丅丅丅) { }

	private void 丛一丘东丝丑丈丛世(PlayerData 丙丄丄丏万丏丑业丘) { }

	private void 丛丂专丛七一七七丑() { }

	private void 丛万丈丛丏丝一上丙() { }

	[IteratorStateMachine(typeof(一丟丟丑丏丄丅专丄))]
	private IEnumerator 东不丘丅三丄丏七上() { }

	private void 丝世丅丆且丆丆丞东() { }

	private void 丞丈业七不业世世丌(int 丙丅且丈丗万上丘丐) { }

	internal void 丞丟丂与与不丙丝丅(bool 丏丆万三丂丁三丘丑) { }

	private void 丟一且不万不丁丁丁(string 丞丟丟上七丗不下丐) { }

	private void 丟一东万丂且丄丏上(object 丂且一丙丅丄丆丕下, EventArgs 三丆专丒丆丙丗丕上) { }

	private void 丟不且丘丕丅丄世丆(bool 上三且七丆丌丐专东, bool 丏上丞万丞丟丗一丞, bool 万且丟丅丐万丘丆丕) { }

	private void 丟与丒丌且丞且丌丆() { }

	internal string 丟丑丌丏丕不业丙下() { }

}
