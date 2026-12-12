//Type is in global namespace

internal class DuelController : VTableHolder, 丌三业丗丞与丕下丅
{
	[CompilerGenerated]
	private sealed class 专专世丛丆丟不丂东 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public DuelController <>4__this; //Field offset: 0x20
		public float relativeX; //Field offset: 0x28
		private Vector3 <current>5__2; //Field offset: 0x2C
		private Vector3 <target>5__3; //Field offset: 0x38
		private float <maxDistanceDelta>5__4; //Field offset: 0x44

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
		public 专专世丛丆丟不丂东(int <>1__state) { }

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

	internal enum 且丒丁且三丗三上专 : int
	{
		None = 0,
		Closed = 1,
		MatchStarted = 2,
	}

	internal enum 世丙东万丛丅东丟下 : int
	{
		None = 0,
		WaitForOpponent = 1,
		OpponentConnected = 2,
		ReadyToStart = 3,
		Playing = 4,
		WaitForPlayerBack = 5,
		RoomClosed = 6,
		End = 7,
		DisconnectInMatch = 8,
		ChangeArea = 9,
	}

	[CompilerGenerated]
	private static Action<Int32> 丄东丈丘丈且丛七下; //Field offset: 0x0
	private const float 丑丂丆世一七丏七丄; //Field offset: 0x0
	internal const string 丏丛丁丕下丆丗万丗; //Field offset: 0x0
	internal static DuelController 上业三三专丝世业世; //Field offset: 0x8
	internal static float 丕丗且上丏丞丆专七; //Field offset: 0x10
	internal static float 丝丏丏世丞东三丛专; //Field offset: 0x14
	internal static float 世东七且丑一丁丒丏; //Field offset: 0x18
	internal static String[] 丝丗丐丒丒一丙业丈; //Field offset: 0x20
	[HideInInspector]
	public CharacterInterfaceV2 myCharacter; //Field offset: 0x30
	[HideInInspector]
	public CharacterInterfaceV2 enemyCharacter; //Field offset: 0x38
	public DuelPlayerInfo myPlayerInfo; //Field offset: 0x40
	public DuelPlayerInfo opponentPlayerInfo; //Field offset: 0x48
	public Transform myCharacterPoint; //Field offset: 0x50
	public Transform enemyCharacterPoint; //Field offset: 0x58
	private float 丂东世丕且一丞丁丈; //Field offset: 0x60
	private float 丛下东业丅丑丙丝不; //Field offset: 0x64
	private float 丝世不下丛丕丁丂丏; //Field offset: 0x68
	private int 下丕且丕丕丁一且丒; //Field offset: 0x6C
	private float 丁丑一丁丅丝与丞丝; //Field offset: 0x70
	private PhotonView 世丄与丛丌丑且世业; //Field offset: 0x78
	[丐丂丅东东丂丂丄丆]
	public 世丙东万丛丅东丟下 gameStatus; //Field offset: 0x80
	[HideInInspector]
	public NetworkStartTable opponentNetworkTable; //Field offset: 0x88
	[HideInInspector]
	public int myRespawnPoints; //Field offset: 0x90
	private bool 专丘三丅且丘世丒三; //Field offset: 0x94
	private bool 丅不丂丌丅丂与丑丂; //Field offset: 0x95
	private bool 丛东丈丕丁丙丑丕七; //Field offset: 0x96
	[HideInInspector]
	public bool betsEnabled; //Field offset: 0x97
	[HideInInspector]
	public bool betsWrongVersion; //Field offset: 0x98
	private bool 丌丗东东世东丝业丕; //Field offset: 0x99
	private bool 与丌且世七且丑一丒; //Field offset: 0x9A
	private bool 丐丙世丑丁七丏丅万; //Field offset: 0x9B
	private bool 丕丆丞丐丌丐丌三上; //Field offset: 0x9C
	private string 东世丕一丝丕且丗丟; //Field offset: 0xA0
	private bool 丈一上专丑丏丙上世; //Field offset: 0xA8
	private bool 丐丑且一七丂业丄丝; //Field offset: 0xA9
	private bool 丆不七业丅丌且丙业; //Field offset: 0xAA
	private bool 丁且丘丅丄下一丌万; //Field offset: 0xAB
	private bool 丂丟丞七丈丗丟上业; //Field offset: 0xAC
	private readonly 专丑业丆三专丄丂丂[] 丗三丝丗丆丛丘且东; //Field offset: 0xB0
	private int 丒丑丗七丟业万丅与; //Field offset: 0xB8
	private int 丟丞丑专丁三丆不丅; //Field offset: 0xBC
	private int 丛丟丐丘万丂丏与业; //Field offset: 0xC0
	internal int 丝丟丘万丘三丂丌与; //Field offset: 0xC4
	private 丑丑丗丂丝丗丕三专 不丞丝业下丞丂上上; //Field offset: 0xC8
	private 丘丒七万丁丅下且丆 丂丙丏丆上丝丞丙丈; //Field offset: 0xD0
	private int 专世与下丐与丌丁不; //Field offset: 0xD8
	private int 一丁丙丆丂丗且丘七; //Field offset: 0xDC
	private float 下东丙丒丆丅丄丗万; //Field offset: 0xE0
	private bool 三且丞丛东与丐一丑; //Field offset: 0xE4
	private bool 丒世丗丆丗与丟且丄; //Field offset: 0xE5
	private bool 与丆七万东三丕与业; //Field offset: 0xE6
	private bool 丌上丛丟丁丆三丆下; //Field offset: 0xE7
	private int 东三丛业不丒丗丅丂; //Field offset: 0xE8

	internal static event Action<Int32> 丄东丈丘丈且丛七下
	{
		[CompilerGenerated]
		internal add { } //Length: 257
		[CompilerGenerated]
		internal remove { } //Length: 257
	}

	public float 丁上丙丌不业丆丒丗
	{
		 get { } //Length: 6
	}

	internal int 丅丈丆丅与不丟丏丏
	{
		internal get { } //Length: 14
		private set { } //Length: 72
	}

	public bool 丆一丈东丟丛丘丘丆
	{
		 get { } //Length: 64
	}

	internal bool 丆丑丗不丐丒专丙一
	{
		internal get { } //Length: 8
	}

	public DuelUIController 丆丘丒丞上万东丝下
	{
		 get { } //Length: 151
	}

	public bool 万丝三丈一丛丐丙万
	{
		 get { } //Length: 235
	}

	public bool 丌丁且丕业专三丟且
	{
		 get { } //Length: 98
	}

	[HideInInspector]
	public string 丗丛下不丌丝丆丁丗
	{
		 get { } //Length: 360
		 set { } //Length: 229
	}

	public bool 丙丆丕丌丏业丑丞丑
	{
		 get { } //Length: 141
	}

	[HideInInspector]
	public 且丒丁且三丗三上专 业且丕丙三丕丁丝丒
	{
		 get { } //Length: 218
		 set { } //Length: 259
	}

	public float 东丌丙丐专上丌丘丒
	{
		 get { } //Length: 14
	}

	private static DuelController() { }

	internal DuelController() { }

	public void AddOpponentToFriends() { }

	private void Awake() { }

	public void DuelPlayerDisconnected(丐下丏丘三丙上三三 一丐丈世丐世丙丙一, bool 专丞一丆丞世丏上丞) { }

	public bool get_canPause() { }

	public DuelUIController get_duelUI() { }

	public bool get_isMaster() { }

	public float get_playingTime() { }

	public 且丒丁且三丗三上专 get_roomStatus() { }

	public bool get_showEnemyCharacter() { }

	public bool get_showMyCharacter() { }

	public float get_timeLeft() { }

	public string get_WinnerID() { }

	public 丙丁丁丗丌丗丁丘丝 GetBetConfigByIndex(int 东三丑丗丟丟丑丘与) { }

	public 专丑业丆三专丄丂丂 GetCurrentBet() { }

	public 丙丁丁丗丌丗丁丘丝 GetSelectedBetChest() { }

	public bool HaveBet() { }

	public void InitializePlayersInfo() { }

	public void MakeBet(int 丘丗世丂业丁丂下下) { }

	public void MoveBetScrollToStart() { }

	private void OnDestroy() { }

	public void OnDisconnectedFromPhoton() { }

	public override bool OnEventFired(byte 东三丑丗丟丟丑丘与, Object[] 丐丂丑丁且上一三丟) { }

	public void OnPetEquipAction(string 丙丏一万东丐丙下丌, string 世一七东七丂不丛与) { }

	public void OnPhotonPlayerDisconnected(丐下丏丘三丙上三三 一丐丈世丐世丙丙一) { }

	public void OpenBet(int 丘丗世丂业丁丂下下) { }

	public void OpponentConnected() { }

	public int PayBetReward(bool 专丌专丗丟丁七丄下) { }

	public void ResetBet() { }

	public void ReturnBet(bool 丗丈丅丞东专上丈丛 = true) { }

	public void RevengeRequest() { }

	public void SendGameLeft() { }

	public void SendMyArmor() { }

	public void SendMyAvatar() { }

	public void SendMyBoots() { }

	public void SendMyCape() { }

	public void SendMyHat() { }

	public void SendMyMask() { }

	public void SendMyPet() { }

	public void SendMySkin() { }

	public void SendMyWeapon() { }

	public void SendMyWearInvisible() { }

	public void set_roomStatus(且丒丁且三丗三上专 丞丟丙丅下万丒丙七) { }

	public void set_WinnerID(string 丞丟丙丅下万丒丙七) { }

	public void SetMyArmor() { }

	public void SetMyAvatar() { }

	public void SetMyBoots() { }

	public void SetMyCape() { }

	public void SetMyHat() { }

	public void SetMyMask() { }

	public void SetMyPet() { }

	public void SetMySkin() { }

	public void SetMyWeapon() { }

	public void SetMyWearInvisible() { }

	public void SetShopEvents() { }

	private void Start() { }

	public void StartDuelMode() { }

	public void StartRevengeMatch() { }

	public void TryMakeBet() { }

	private void Update() { }

	public void UpdateCharactersInfo() { }

	private void 一丆丆丐丈不丗丐丅(string 三丄丛丛丌丂三丂丏) { }

	private void 一丞丝不上丘上丒丞(丐下丏丘三丙上三三 一丐丈世丐世丙丙一) { }

	private void 丂下丙丗一丈丘丅三() { }

	internal void 丂丞七丟丆丂下丗三(string 丄东丁丌不丝丈丗专) { }

	private void 七专七三一不丆三丞() { }

	internal void 丄专下三丟丝不丁三(string 丙一下丒丗万一三丐, string 丈丞丟丆一七下世东) { }

	internal void 丄专下三丟丝不丁三(string 丙一下丒丗万一三丐, string 丈丞丟丆一七下世东, int 丄丙下东丒丁丟丆与) { }

	private void 丄丘丈与丅七下丐丝() { }

	private void 丅丑业丞丘丟一东丂() { }

	private void 丆丂丕三丑且且丙丗(且丒丁且三丗三上专 上丌丗不丏业丙且丂) { }

	internal void 丆不上丛丙丗丘丗不() { }

	internal void 丆且三丅丆丂丅丌不(bool 业丕丟丁丏业专丈专, bool 丕丝万丅丏一丂丁不, bool 丅丅不丌且一与丞东, bool 七丆丈与与丅丕丈一) { }

	private void 万与世专丌丕丐东且(bool 丆丗上丒上丐丗下丏) { }

	private void 万丒丛丌上丙丙与三(int 世丙七一丐且万丅三, int 三下丆丄丏七丈丆三, int 七不丘世丑且丆上丑, int 丟丌丄丈丝一丆丐世, int 丝丗专丂万不丟丁世, bool 丛丌丒丏丏丟丙下且) { }

	private CharacterInterfaceV2 丈丂丏丘丐与丈丆上(Transform 丂专丗丏丁丑丁东下) { }

	private void 丈七丐下丁东东丅丒(CategoryNames 丗一专丁不丘下丞东) { }

	internal bool 丈丄丙东丘丅一丞专() { }

	internal void 丈上丁业下丅一且丑(string 丌万世万丞七丕万丙) { }

	private void 丈世专下丑专七世丞() { }

	internal void 三丈万丅世丛且业业(string 丆丛下丈丆丈业一世, bool 上不丘丕丐一丏专丏) { }

	private void 三三专万丏业丐丗一() { }

	[CompilerGenerated]
	private void 上丆不丄丂万一丛丒(string 三丄丛丛丌丂三丂丏) { }

	private void 上专丂丈丞丗丆七与() { }

	internal bool 上丙丏丑丂三且一丈() { }

	private void 下丁丂下丑七丘丟七(string 三丄丛丛丌丂三丂丏) { }

	internal void 下三丌七丑万丏丟一(string 丄上丞万丕万三专不) { }

	private void 下丗丕七七丛下丘丏() { }

	internal int 丌丁丒丘且丈丝三丒(bool 专丌专丗丟丁七丄下) { }

	private void 丌万东丐万丝七丈丟(float 丙世万丟丞丅上与丂) { }

	private void 丌丗专丟丕三丄下丈(bool 丛丌丒丏丏丟丙下且) { }

	private void 丌东不万丕东业丏万(string 三丄丛丛丌丂三丂丏) { }

	private void 不丄三专丐丄丑丅专() { }

	[CompilerGenerated]
	internal static void 不丅丝下丒丟且丏下(Action<Int32> 丞丟丙丅下万丒丙七) { }

	private void 不丑万丆丐下七丅丗(丘丒七万丁丅下且丆 三东上丏一丅且上专, int 丕丑丂丛业丅东丐丙, Action 三一丒一丑下丌专且) { }

	private void 不世丝七丄丏不东丕() { }

	private 专丑业丆三专丄丂丂 不丘专与丐世上丕万(int 东三丑丗丟丟丑丘与) { }

	private void 不东丄专万丈丆东业(int 丞丟丙丅下万丒丙七) { }

	private void 与三下丅丏下丒上与() { }

	[CompilerGenerated]
	private void 与与丐丘丟一丕东丁() { }

	internal int 丑丂丄丝世万丏且世() { }

	internal void 丑七丑丒世丁丑下丅(Byte[] 世业丞丌丝丈丆丂丕) { }

	private bool 丑丒丂丏丟丂上丅不(int 丕丑丂丛业丅东丐丙) { }

	private void 丑丝七与丞丛丗丛一(int 东三丑丗丟丟丑丘与) { }

	private void 丑丝丄不七东丘专丘(bool 上丝丙丐丒丆专丕不 = false) { }

	private NetworkStartTable 丒丘丟业丒丛丐丐丒() { }

	private void 且丙丒不丌一丘业丒() { }

	private void 丕丆且丟丐丆万丞世(string 且下世丛东丝丟丘丂) { }

	internal 三东不丁丟丛专一丝 丕万且不与丟丟专丏() { }

	private void 丕丕七丝万下与且专(int 丒丕三丗七且丑丄且) { }

	internal void 丕丟一丂专丕丏东丟(string 三丄丛丛丌丂三丂丏) { }

	internal void 世七七且丄丑上丗不(float 业丏丝不业丆上丌丝, int 丑丗丗东丏丒丗丛一) { }

	[CompilerGenerated]
	internal static void 世与丑丆丛丄不丞丏(Action<Int32> 丞丟丙丅下万丒丙七) { }

	private void 世且专丅一丌丑丁业(float 丙世万丟丞丅上与丂) { }

	internal void 世东丅专七一不丌东(float 业丏丝不业丆上丌丝) { }

	private void 丙丆一下与专丗世丞() { }

	private void 丙丗丟与丁三丈专丗(int 丘丗世丂业丁丂下下) { }

	private void 丙业丒三丅丒丈丞上(CategoryNames 丗一专丁不丘下丞东, string 丁丈且一丄丅丁丟与) { }

	[IteratorStateMachine(typeof(专专世丛丆丟不丂东))]
	private IEnumerator 丙丛且丞丙丈三丐万(float 七丝丏丌丐七且下丟) { }

	internal void 丙丝丁专七东专七业(string 丄丅丄丂丂业专万不, Byte[] 世业丞丌丝丈丆丂丕) { }

	internal void 丙丝丁专七东专七业(string 丄丅丄丂丂业专万不) { }

	private void 业丑与丏丁东丏丆丅() { }

	private void 业丒丆下丑万七业下(int 一丏丏丏七丒丁且且, int 丙丞丏三丟东丞一丄) { }

	internal void 业且丞七丞丟与万上(float 业丏丝不业丆上丌丝, int 丑丗丗东丏丒丗丛一) { }

	private void 丛丙一丘丅下丟丈丕(int 东三丑丗丟丟丑丘与) { }

	internal void 丝丅专丒且丌丌丅专(string 东丘丗丒丁丂东东且) { }

	private void 丝上丙丑丗丂丟丂丙(CategoryNames 丗一专丁不丘下丞东, string 丁丈且一丄丅丁丟与, string 下丈丄丑上丘丁丁丞) { }

	private void 丞丆丄丄丐丁不与丕() { }

	private void 丞三丅丏三丑东与丟() { }

	private void 丞世且丁七且上专丑(string 丙丝不一且一七下丈) { }

	internal void 丞丞丝东丗一丄三不() { }

	private void 丟丄万不丕丅丄丙丝() { }

}
