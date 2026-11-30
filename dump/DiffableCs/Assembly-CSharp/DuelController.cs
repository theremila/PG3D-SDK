//Type is in global namespace

internal class DuelController : VTableHolder, 三上丏丆东丙下丂丐
{
	[CompilerGenerated]
	private sealed class 一丂丟丄专一不丑专 : IEnumerator<Object>, IEnumerator, IDisposable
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
		public 一丂丟丄专一不丑专(int <>1__state) { }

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

	internal enum 三下丕丐丙丅七下下 : int
	{
		None = 0,
		Closed = 1,
		MatchStarted = 2,
	}

	internal enum 丐万丒不丞丅丁万丌 : int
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
	private static Action<Int32> 丒丟丌东丅三七下东; //Field offset: 0x0
	private const float 丞丛丛丈东丒与丗丞; //Field offset: 0x0
	internal const string 与万下丈三上丑丁丈; //Field offset: 0x0
	internal static DuelController 下万丝丛业丁一丕丁; //Field offset: 0x8
	internal static float 世丑丟丌不丕丄丌专; //Field offset: 0x10
	internal static float 丑丕东丑与上丅七丁; //Field offset: 0x14
	internal static float 丑东东丒三丐丑丛不; //Field offset: 0x18
	internal static String[] 丙万丕丘丙不东世不; //Field offset: 0x20
	[HideInInspector]
	public CharacterInterfaceV2 myCharacter; //Field offset: 0x30
	[HideInInspector]
	public CharacterInterfaceV2 enemyCharacter; //Field offset: 0x38
	public DuelPlayerInfo myPlayerInfo; //Field offset: 0x40
	public DuelPlayerInfo opponentPlayerInfo; //Field offset: 0x48
	public Transform myCharacterPoint; //Field offset: 0x50
	public Transform enemyCharacterPoint; //Field offset: 0x58
	private float 丞丌丙丞丏丞丘三世; //Field offset: 0x60
	private float 专一与七丘丛丄世不; //Field offset: 0x64
	private float 三世丏东与且世七丌; //Field offset: 0x68
	private int 丂丟丙丗丞丞与丁丌; //Field offset: 0x6C
	private float 丐丂上业且东七丁丕; //Field offset: 0x70
	private PhotonView 丞万下且丄与上且丙; //Field offset: 0x78
	[七世与丄专丌丁七东]
	public 丐万丒不丞丅丁万丌 gameStatus; //Field offset: 0x80
	[HideInInspector]
	public NetworkStartTable opponentNetworkTable; //Field offset: 0x88
	[HideInInspector]
	public int myRespawnPoints; //Field offset: 0x90
	private bool 不丑丞丒东丁丐丏世; //Field offset: 0x94
	private bool 三不与丗丛一丕丕丏; //Field offset: 0x95
	private bool 丅丙丘丛丒丛丐丝丁; //Field offset: 0x96
	[HideInInspector]
	public bool betsEnabled; //Field offset: 0x97
	[HideInInspector]
	public bool betsWrongVersion; //Field offset: 0x98
	private bool 丌丗下丂丅丙一丛丞; //Field offset: 0x99
	private bool 丁丁丄丆丙丌与丈丆; //Field offset: 0x9A
	private bool 与丒丑丘丄丈丞上一; //Field offset: 0x9B
	private bool 七丂一东丆业丘上下; //Field offset: 0x9C
	private string 丈丒一上专丝丒丑丗; //Field offset: 0xA0
	private bool 丄丕丁业丏上丞丅丌; //Field offset: 0xA8
	private bool 丞且与丝丒七一丞丐; //Field offset: 0xA9
	private bool 东丛丄专业七丒丆丂; //Field offset: 0xAA
	private bool 丄丟丌丄与丙丛丐丌; //Field offset: 0xAB
	private bool 丛与丅世丗东专东丝; //Field offset: 0xAC
	private readonly 丗丄丝丝丄丒丂丆丆[] 丂丈专丐丌世丞不丆; //Field offset: 0xB0
	private int 丗丆丑丛东丘丑丒丒; //Field offset: 0xB8
	private int 上丕丘丞丞且丞上丆; //Field offset: 0xBC
	private int 丘丙不业丕丟丒丂三; //Field offset: 0xC0
	internal int 万世丌丞丈丛与三上; //Field offset: 0xC4
	private 丁丕三丟业丟七专不 丁七丆丌丈丕丄三一; //Field offset: 0xC8
	private 七丈丂专丐丒丄专东 专丟东一丈丒丅丐丏; //Field offset: 0xD0
	private int 丁丐下丈七丂业丈与; //Field offset: 0xD8
	private int 丈丗东七丈丏丐丆丆; //Field offset: 0xDC
	private float 下丟丘丗丗丆丗丛上; //Field offset: 0xE0
	private bool 且丝丆与丞丗丂三丁; //Field offset: 0xE4
	private bool 丛丝不专丂不丂丒丗; //Field offset: 0xE5
	private bool 万不丈业丈不东三专; //Field offset: 0xE6
	private bool 专不丐丌与东上丗专; //Field offset: 0xE7
	private int 万丌丁丝丁下专丕丐; //Field offset: 0xE8

	internal static event Action<Int32> 丒丟丌东丅三七下东
	{
		[CompilerGenerated]
		internal add { } //Length: 257
		[CompilerGenerated]
		internal remove { } //Length: 257
	}

	public bool 丂东丑与丝丟丞丄丞
	{
		 get { } //Length: 235
	}

	internal int 七万三东丞三且丈丄
	{
		internal get { } //Length: 14
		private set { } //Length: 72
	}

	[HideInInspector]
	public string 七丈丏三下东丒丂丛
	{
		 get { } //Length: 360
		 set { } //Length: 229
	}

	public bool 七丙丙丙丕丁万丗七
	{
		 get { } //Length: 141
	}

	public DuelUIController 三与丆专丙业丄丗不
	{
		 get { } //Length: 151
	}

	public float 丌丞丆专丒不丘丑丗
	{
		 get { } //Length: 6
	}

	public bool 丑丑专万丗不丐丌丌
	{
		 get { } //Length: 98
	}

	public bool 世丄丌丐丂不丁丆丈
	{
		 get { } //Length: 64
	}

	public float 丛丅丈与下丆丒上且
	{
		 get { } //Length: 14
	}

	[HideInInspector]
	public 三下丕丐丙丅七下下 东丗丝丛七东丑七丌
	{
		 get { } //Length: 218
		 set { } //Length: 259
	}

	internal bool 丝一不专三东七丅下
	{
		internal get { } //Length: 8
	}

	private static DuelController() { }

	internal DuelController() { }

	public void AddOpponentToFriends() { }

	private void Awake() { }

	public void DuelPlayerDisconnected(丆与丘万丌丒丒丌丁 丝丆丈丌丟丄丑下丌, bool 丐丟丝丌三丈丑万丅) { }

	public bool get_canPause() { }

	public DuelUIController get_duelUI() { }

	public bool get_isMaster() { }

	public float get_playingTime() { }

	public 三下丕丐丙丅七下下 get_roomStatus() { }

	public bool get_showEnemyCharacter() { }

	public bool get_showMyCharacter() { }

	public float get_timeLeft() { }

	public string get_WinnerID() { }

	public 上上世丏丟丁丝一三 GetBetConfigByIndex(int 丏丛七专三丕丆世一) { }

	public 丗丄丝丝丄丒丂丆丆 GetCurrentBet() { }

	public 上上世丏丟丁丝一三 GetSelectedBetChest() { }

	public bool HaveBet() { }

	public void InitializePlayersInfo() { }

	public void MakeBet(int 丟丛不世七且丌万不) { }

	public void MoveBetScrollToStart() { }

	private void OnDestroy() { }

	public void OnDisconnectedFromPhoton() { }

	public override bool OnEventFired(byte 丏丛七专三丕丆世一, Object[] 丌丗与丈丂下丂丛七) { }

	public void OnPetEquipAction(string 三丕丏专东丛丐丑丆, string 丑丏下上万上下且丛) { }

	public void OnPhotonPlayerDisconnected(丆与丘万丌丒丒丌丁 丝丆丈丌丟丄丑下丌) { }

	public void OpenBet(int 丟丛不世七且丌万不) { }

	public void OpponentConnected() { }

	public int PayBetReward(bool 丐丏丙丂丗世丕东万) { }

	public void ResetBet() { }

	public void ReturnBet(bool 丆丛一丅丐丐丟万丟 = true) { }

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

	public void set_roomStatus(三下丕丐丙丅七下下 丞丟丟上七丗不下丐) { }

	public void set_WinnerID(string 丞丟丟上七丗不下丐) { }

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

	private CharacterInterfaceV2 一丁丛专丞丟丈丐丛(Transform 丑丛万专丌丙丘世丂) { }

	internal void 一万业不丌一丙丙万(string 世世丈下丆丟丆业下, string 丅万下丒丕上不三上, int 一丑丁世专东丂丛丄) { }

	internal void 一万业不丌一丙丙万(string 世世丈下丆丟丆业下, string 丅万下丒丕上不三上) { }

	internal void 一下丂丈丄丙丝丏丘(bool 丛丞丈丌东专丏七丂, bool 一丆丐丝丟与业丄丘, bool 丝丝世丕丘且丘专且, bool 世上丛丗丏丞丌丐丘) { }

	internal void 一丌丐丏丁专世丄丞(Byte[] 丏专三丂上丞丕丒丕) { }

	private void 丂且丘三丈丆丟万丞(int 专业上上不丅万丐丕, int 万丞专丆丞上丒三丁, int 七专丙丝丄丙东丟丏, int 丈七丂丒东三万丕丆, int 丅丄专不万丝七且丌, bool 下丕一丌丟不三丙且) { }

	internal void 七万丌下丄丂专与丂(string 丛上丟丞与上丄丒丝) { }

	private void 丄丗丕丂一东丞业丅(int 丏丛七专三丕丆世一) { }

	private void 丆上丝丒丙丐世丌丐() { }

	internal 丁不上丒丝丏东丈丅 丆丏世丕下丁丐丆七() { }

	private void 丆世丁三专丝丏丘下() { }

	internal void 万丗丆上丅七七丅丈(float 丞业七万一丞丂上丝, int 下且丞东丂丗业下丁) { }

	private void 丈丄丂丕丁丆丄丒东() { }

	private void 三丐丌丕下丕丅一丑(CategoryNames 丛丄丏丛丟丐不丞丐, string 丛丒丆七丟下丗丂丄) { }

	private void 上丟丒丐不丁一丙世() { }

	private void 下丂丟不丏丌丒下丝(int 丌丒与丑东丙丟丅丏, int 丕丕上丏一丅七丌丘) { }

	internal void 下丌丈丞业万上丞三(string 三不丂丂丏三丑万一) { }

	private void 下丕上上丞丕丘七与(string 丟丝万丏丟丑丈丗业) { }

	[CompilerGenerated]
	private void 丌一丂万丛东丐东丛() { }

	private void 丌丁丌万丘一丏丟丁(七丈丂专丐丒丄专东 丑且且业丛与三丑业, int 丞东丙丄丑丈专丝丆, Action 丝下与与下三丗三三) { }

	private void 丌丐丞且丝丄丟丝丄() { }

	private void 丌丒七东丟丐一丈且(string 丟丝万丏丟丑丈丗业) { }

	private void 不丌丞业丒丛万东一() { }

	private void 不丏丐业丄丈专丏丌() { }

	internal int 与丈丏丏世丈丆丙不() { }

	internal void 与丌丘丛下丂丆万丌(float 丞业七万一丞丂上丝) { }

	private void 丏丆上丈丙丛一丄不(bool 下丕一丌丟不三丙且) { }

	private void 丏世一丁且丏丞业丕(int 丟丛不世七且丌万不) { }

	private void 丏业丐丒丂丌丝东万() { }

	internal void 丐且丙三上丘丘丗上(string 丈丐丄万丌丕不业丏) { }

	private void 丑丏丞且丞业东丆专(string 丟丝万丏丟丑丈丗业) { }

	[CompilerGenerated]
	private void 丑丝业丌且丂丒万上(string 丟丝万丏丟丑丈丗业) { }

	private void 丒丑丕专丈一与丂与(int 丏丛七专三丕丆世一) { }

	internal void 专丆下丐业丟且丐下() { }

	[IteratorStateMachine(typeof(一丂丟丄专一不丑专))]
	private IEnumerator 专丌东三丗与丁丈丘(float 丛丝世下丝丕丝不丅) { }

	private void 专丛丛丆万丆七丏丑() { }

	[CompilerGenerated]
	internal static void 丗七七丆丅丕三丛三(Action<Int32> 丞丟丟上七丗不下丐) { }

	private bool 丗丅七三且丘下丕下(int 丞东丙丄丑丈专丝丆) { }

	private void 丗丆丅丆丂丑业专丛(三下丕丐丙丅七下下 丁丁世丛专且丈与丙) { }

	private void 丗丆丌丐一一丈不业(丆与丘万丌丒丒丌丁 丝丆丈丌丟丄丑下丌) { }

	internal void 丗丗丘丟丞丒丐丞七(float 丞业七万一丞丂上丝, int 下且丞东丂丗业下丁) { }

	internal void 且丗丌丁丒丏且丅且(string 下且丄丗万丗丄丛丏) { }

	internal void 且丗丌丁丒丏且丅且(string 下且丄丗万丗丄丛丏, Byte[] 丏专三丂上丞丕丒丕) { }

	internal void 且丘丘丕一上丟丟七() { }

	internal void 且丞丂丅一丑七丂丅(string 丟丝万丏丟丑丈丗业) { }

	internal void 丕一七丕且专丌丏丐(string 丑丐丕丒丗丞丅丁丈) { }

	private void 丕上丅丆三丗世与专() { }

	private void 丕丝一丝丞七一东丘() { }

	private void 世丂丈三丌丐业东与(bool 东丂丌丞一丟丁万世) { }

	private void 世丂专且一丛与丌丞(int 丞丟丟上七丗不下丐) { }

	private void 丘一丕不丕丘丕丄不(float 丞丐丞丕丙丟丐专丛) { }

	[CompilerGenerated]
	internal static void 丘丒丌世丗专七丏且(Action<Int32> 丞丟丟上七丗不下丐) { }

	private void 丘丛丏三丆丝丕丘东(float 丞丐丞丕丙丟丐专丛) { }

	internal void 丙与三且丐丑丟不专(string 三丟三丛业丈丅专世, bool 不三七丞七丛一丑不) { }

	private void 丙与专丞丐一丂且东(bool 丆丌丐丒上丞丙上业 = false) { }

	private void 丙丐丌世上丟与三丒() { }

	private void 丙丗世下丝丝丅丂丞() { }

	private void 丙东且丒丙丐丝丐不() { }

	internal bool 业丝丁世上丄丏不丈() { }

	private void 丛丂丞丈世丕丕丘业() { }

	private void 丛丄三丟丐上且世专() { }

	private 丗丄丝丝丄丒丂丆丆 丛丄专世丂东丞万与(int 丏丛七专三丕丆世一) { }

	private void 丛不丌七三业且丟丆() { }

	private void 丛丘丑丘丘与丈丟丁(CategoryNames 丛丄丏丛丟丐不丞丐, string 丛丒丆七丟下丗丂丄, string 丌丙丛丕丄丌丛业且) { }

	internal bool 丛丟丛丕世东丕丅丘() { }

	private void 东万不丈三丐且丒一(CategoryNames 丛丄丏丛丟丐不丞丐) { }

	private void 东上万丛世东上丙丝(string 上三丗业丟上丆三丌) { }

	private void 东丝丄丁一丘丗丈业(int 丗丁丈丒丕三丗东丅) { }

	private NetworkStartTable 丞丌丝上丁丑丄丁世() { }

	private void 丞丒不三丆丆丄丒丅(string 丏丙下下万世丒丏七) { }

	internal int 丞丛丛专丁不业丅丆(bool 丐丏丙丂丗世丕东万) { }

}
