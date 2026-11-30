//Type is in global namespace

internal sealed class DungeonsController : VTableHolder, 三上丏丆东丙下丂丐
{
	public enum 丂丗丅丟丅上且业丗 : int
	{
		KillBoss = 0,
		GetKey = 1,
		DestroyGenerator = 2,
		GetFlask = 3,
	}

	public enum 七世丏丐丑丐七丌与 : int
	{
		SquadMember = 0,
		Boss = 1,
		Key = 2,
		Door = 3,
		Hive = 4,
		Stone = 5,
		Altar = 6,
	}

	internal enum 三下丕丐丙丅七下下 : int
	{
		None = 0,
		WaitPlayers = 1,
		PrepareTimer = 2,
		InGame = 3,
		Finished = 4,
	}

	internal static int 丗丏丘丐下丏丐七与; //Field offset: 0x0
	private const int 丂不丏与东丄丙丘丄; //Field offset: 0x0
	private const float 七丗与丄三万丟丄专; //Field offset: 0x0
	private const float 丞业七万一丞丂上丝; //Field offset: 0x0
	internal static int 丄丐下丄丒且七丟下; //Field offset: 0x4
	internal static DungeonsController 下万丝丛业丁一丕丁; //Field offset: 0x8
	internal static bool 丏丝世世世丗丗不三; //Field offset: 0x10
	private static string 丛丙丐下三三三丝丗; //Field offset: 0x18
	private static readonly string 万一丌专丏丌上三与; //Field offset: 0x20
	[CompilerGenerated]
	private static Action<丆与丘万丌丒丒丌丁> 不丁丅丕丁丅万丒丙; //Field offset: 0x28
	[CompilerGenerated]
	private static Action 七七丗丟丞与下丞专; //Field offset: 0x30
	[CompilerGenerated]
	private static Action<丆与丘万丌丒丒丌丁> 丗丁丁丕丕丌业东丅; //Field offset: 0x38
	[CompilerGenerated]
	private static Action<丆与丘万丌丒丒丌丁> 丄万丗丒下丙丏专丌; //Field offset: 0x40
	[CompilerGenerated]
	private static Action 丕丁丐七丂万三丐专; //Field offset: 0x48
	private Nullable<上业七东一丘丞丄丄> 丙丗一丐万业丕东丝; //Field offset: 0x30
	[丂且丙丏且丂丟业丂]
	public 三下丕丐丙丅七下下 roomStatus; //Field offset: 0x38
	[丂且丙丏且丂丟业丂]
	public 三下丕丐丙丅七下下 lastRoomStatus; //Field offset: 0x3C
	private bool 不丐下七不丄丒丁丂; //Field offset: 0x40
	private float 丞丌丙丞丏丞丘三世; //Field offset: 0x44
	private PhotonView 丞万下且丄与上且丙; //Field offset: 0x48
	[SerializeField]
	internal List<NetworkStartTable> team; //Field offset: 0x50
	internal List<NetworkStartTable> 丟三丒一丆业丗丈三; //Field offset: 0x58
	public List<丆与丘万丌丒丒丌丁> connectingTeam; //Field offset: 0x60
	private List<丆与丘万丌丒丒丌丁> 丐丅丛七丏丈丟七且; //Field offset: 0x68
	public bool playerStarted; //Field offset: 0x70
	public bool matchStarted; //Field offset: 0x71
	public bool goInterfaceShowed; //Field offset: 0x72
	private float 丑不业东丈丗丙丙丐; //Field offset: 0x74
	private float 三世丏东与且世七丌; //Field offset: 0x78
	private float 丙七丅七丄万丂丕丄; //Field offset: 0x7C
	internal List<DungeonSpawnPoint> 丗业丆一丗丌与丙一; //Field offset: 0x80
	public DungeonsPlayerPoints playerPoints; //Field offset: 0x88
	private bool 丁丗与丝业丟丌丝三; //Field offset: 0x90
	internal bool 丛业丂上且与与一丝; //Field offset: 0x91
	public Dictionary<Int32, 与且丝丐丞万丅世丟> connectingPlayerCharacters; //Field offset: 0x98
	public Dictionary<Int32, 与且丝丐丞万丅世丟> connectingPlayerCharactersBuffer; //Field offset: 0xA0
	private 丈丄世东丕丞七丐丝 丂丟下丈不丆丗丑上; //Field offset: 0xA8
	[SerializeField]
	internal List<丂世东且上丝丆一不> squadInfo; //Field offset: 0xB0
	private WorldPosIndicationItem_Distanced[] 丞且丅专丟丏不业丁; //Field offset: 0xB8
	internal bool 下万丐一专丒丝上丆; //Field offset: 0xC0
	private int 下丈丝丐丏丕丂丏丒; //Field offset: 0xC4
	private int 丝业不丟丛丒丌丁丘; //Field offset: 0xC8
	[SerializeField]
	private List<BonuseWithWeight> _listBonuseWithWeight; //Field offset: 0xD0
	internal Dictionary<丛丈丐万丄丝丟七上, Single> 丘丐与七且丈丑丛下; //Field offset: 0xD8
	public float lifeTimeBonuse; //Field offset: 0xE0
	private bool 三三丕丝且丝丂七且; //Field offset: 0xE4

	internal static event Action 七七丗丟丞与下丞专
	{
		[CompilerGenerated]
		internal add { } //Length: 242
		[CompilerGenerated]
		internal remove { } //Length: 242
	}

	internal static event Action<丆与丘万丌丒丒丌丁> 丄万丗丒下丙丏专丌
	{
		[CompilerGenerated]
		internal add { } //Length: 261
		[CompilerGenerated]
		internal remove { } //Length: 261
	}

	internal static event Action<丆与丘万丌丒丒丌丁> 不丁丅丕丁丅万丒丙
	{
		[CompilerGenerated]
		internal add { } //Length: 261
		[CompilerGenerated]
		internal remove { } //Length: 261
	}

	internal static event Action<丆与丘万丌丒丒丌丁> 丗丁丁丕丕丌业东丅
	{
		[CompilerGenerated]
		internal add { } //Length: 261
		[CompilerGenerated]
		internal remove { } //Length: 261
	}

	internal static event Action 丕丁丐七丂万三丐专
	{
		[CompilerGenerated]
		internal add { } //Length: 242
		[CompilerGenerated]
		internal remove { } //Length: 242
	}

	internal float 一业上与且丘且与丒
	{
		internal get { } //Length: 83
	}

	internal static int 丁丗东且专丁七上丗
	{
		internal get { } //Length: 398
	}

	internal static float 丂丗与万万且丐丙丘
	{
		internal get { } //Length: 438
	}

	internal static float 七丐丁专丝丅丆丌与
	{
		internal get { } //Length: 524
	}

	internal static bool 丈丑不丙丈万丁丈七
	{
		internal get { } //Length: 388
	}

	public float 丌丞丆专丒不丘丑丗
	{
		 get { } //Length: 6
	}

	internal static int 不世世丙丅丄丄丄丅
	{
		internal get { } //Length: 386
	}

	internal static float 丏与七专一七一一丅
	{
		internal get { } //Length: 83
	}

	public bool 丑丑专万丗不丐丌丌
	{
		 get { } //Length: 67
	}

	public float 丑丑丛不专不下丝丗
	{
		 get { } //Length: 83
	}

	internal static float 丑且丆东不丘丘且三
	{
		internal get { } //Length: 438
	}

	public float 丒丐丝丁丏丒专丆业
	{
		 get { } //Length: 83
	}

	public bool 世丄丌丐丂不丁丆丈
	{
		 get { } //Length: 64
	}

	public 上业七东一丘丞丄丄 世下丌丅七与一丝不
	{
		 get { } //Length: 396
	}

	internal static float 丘丟丏上丏丂丙丆不
	{
		internal get { } //Length: 524
	}

	internal static int 丛丅丏万丁丌世丒世
	{
		internal get { } //Length: 398
	}

	public 三下丕丐丙丅七下下 丝丌丛世丆丗专丟丂
	{
		 get { } //Length: 260
		 set { } //Length: 478
	}

	private static int 丟丛丙丗丂丐丏丐世
	{
		private get { } //Length: 102
	}

	private static DungeonsController() { }

	internal DungeonsController() { }

	private void Awake() { }

	public bool CheckForEndRound() { }

	public void DestroyMyPlayer() { }

	public bool get_canPause() { }

	public 上业七东一丘丞丄丄 get_dungeonDifficulty() { }

	public bool get_isMaster() { }

	public float get_mobModuleDPSMultiplier() { }

	public float get_mobPlayerResistMultiplier() { }

	public 三下丕丐丙丅七下下 get_roomStatusGlobal() { }

	public float get_timeLeft() { }

	public 与且丝丐丞万丅世丟 GetCharacterForConnectingPlayer(丆与丘万丌丒丒丌丁 丝丆丈丌丟丄丑下丌) { }

	public 与且丝丐丞万丅世丟 GetCharacterForConnectingPlayerNotCreate(丆与丘万丌丒丒丌丁 丝丆丈丌丟丄丑下丌) { }

	private void LateUpdate() { }

	private void OnDestroy() { }

	public override bool OnEventFired(byte 丞丌七丄丝丈与且且, Object[] 丌丗与丈丂下丂丛七) { }

	private void OnMasterClientSwitched(丆与丘万丌丒丒丌丁 丝丆丈丌丟丄丑下丌) { }

	private void OnPhotonCustomRoomPropertiesChanged(Hashtable 上不丝三丟丟上丟业) { }

	private void OnPhotonPlayerConnected(丆与丘万丌丒丒丌丁 丝丆丈丌丟丄丑下丌) { }

	private void OnPhotonPlayerDisconnected(丆与丘万丌丒丒丌丁 丝丆丈丌丟丄丑下丌) { }

	public void set_roomStatusGlobal(三下丕丐丙丅七下下 丞丟丟上七丗不下丐) { }

	private void Start() { }

	private void Update() { }

	internal static float 一丐丘世丗一丒与丐(上业七东一丘丞丄丄 专丝丑世万上上三丆) { }

	internal void 丁上丛丛丌东丛丟丅(float 丞丗七业三万丝三丂) { }

	internal float 丂丐丂七三业东丛丗() { }

	private void 丂丝丐丟东丘世丝上() { }

	internal static Texture 七丂东下丏与一丛丁(七世丏丐丑丐七丌与 上万万东丆下世丛业) { }

	[CompilerGenerated]
	internal static void 七丒丐下丝丏世上一(Action<丆与丘万丌丒丒丌丁> 丞丟丟上七丗不下丐) { }

	internal static float 七专丄丘三丅丈下丒(上业七东一丘丞丄丄 专丝丑世万上上三丆) { }

	internal static void 丄业丏世丝丞专丗三(int 七一三丛丒丆三上丏, bool 业丆丆七万下业丆丒 = false) { }

	private void 丅丝与丅世专丈且上() { }

	[CompilerGenerated]
	internal static void 丅丟东丈丛下三不东(Action 丞丟丟上七丗不下丐) { }

	private void 丆丂丑丝专丛七东上(int 丒丝七丂丄与下丕丛) { }

	private void 丆上丝丒丙丐世丌丐() { }

	private void 丆丘丗丘下丂丅且丐() { }

	private void 万丏上万丞丐丘不丞() { }

	private void 三丑一丁丏世一丕丐() { }

	internal static float 上下丙丙三业不丑下() { }

	internal void 上业丙世万下丐万丄(float 丆丂丂七与丂专丈专) { }

	private void 上丟丒丐不丁一丙世() { }

	private void 下丂丟不丏丌丒下丝(bool 丑丗丟丛丕丂丁七业) { }

	private static int 下丆丆丒丝丗不丐专() { }

	internal static void 下上丂丈丅业丛丙丞(string 丞丝丒万丄上丒丅丑) { }

	internal static float 下不丐丝上丆丑丏丕() { }

	internal void 下专丕丑七东七七丏(float 且丆万一且东丘丒一) { }

	private void 下丙丒丛丕丞专丏丑(int 丒丝七丂丄与下丕丛) { }

	[CompilerGenerated]
	internal static void 丌丗丆上丈丂一下丝(Action<丆与丘万丌丒丒丌丁> 丞丟丟上七丗不下丐) { }

	private void 不丄丛丁与丒世丛七() { }

	[CompilerGenerated]
	internal static void 不丏一且丌丘丛世三(Action 丞丟丟上七丗不下丐) { }

	internal static int 不丏丂东丙丂丙丆丐() { }

	private void 不丏丝丅丂七丙丌丐(三下丕丐丙丅七下下 丁丁世丛专且丈与丙) { }

	private void 不世业丑万与丝丐丁() { }

	internal static void 不丘丑且丙一丒世丈() { }

	private void 与丙业且丗东丘丄丘(int 丂且一丙丅丄丆丕下, int 丟丝万丏丟丑丈丗业) { }

	internal void 丏丏丗业东七东丛万(float 丞业七万一丞丂上丝) { }

	[CompilerGenerated]
	internal static void 丑与下下丁丛业丁丟(Action 丞丟丟上七丗不下丐) { }

	[CompilerGenerated]
	internal static void 丒上丕三与东丙丁上(Action 丞丟丟上七丗不下丐) { }

	private void 丒专下丂丛丅丞丕东(float 丞业七万一丞丂上丝) { }

	internal static int 专上上上七且丕丆丙() { }

	internal static float 专丟与与丌丝丞丛丒() { }

	[CompilerGenerated]
	internal static void 丕丆丑丌丐丂与且下(Action<丆与丘万丌丒丒丌丁> 丞丟丟上七丗不下丐) { }

	[CompilerGenerated]
	internal static void 丕丗丐东世丆丗与东(Action<丆与丘万丌丒丒丌丁> 丞丟丟上七丗不下丐) { }

	internal void 世丙丛丟万上丏与与(万专世七丙丅与丙丂 丆不丄丞丁业丙丅丆) { }

	private void 丘丑世三与丂不丗丟() { }

	private void 丙丂丗上丐万丛丆丒() { }

	internal static void 丙丄下一不丏丝丙丞() { }

	internal static float 丙业丅上丕丄不丅丁() { }

	internal void 业下丑丏上丁丂三一() { }

	private bool 业丘丒且丗专东丛丝() { }

	private void 丛丂丞丈世丕丕丘业() { }

	[CompilerGenerated]
	internal static void 丛丏万七七丛下丞上(Action<丆与丘万丌丒丒丌丁> 丞丟丟上七丗不下丐) { }

	private Color 丛丒丌丝丌丛东专丘(int 不丕万世丁丂万世专) { }

	internal static void 丝丐丘丕丙三一丒丛(int 七一三丛丒丆三上丏, int 丗丁丈丒丕三丗东丅) { }

	internal static float 丝丕丂万三丌丟丑七() { }

	internal static bool 丝丙丆丙丌丝与丏万() { }

	[CompilerGenerated]
	internal static void 丞丂丕丌丑业业东万(Action<丆与丘万丌丒丒丌丁> 丞丟丟上七丗不下丐) { }

	internal static int 丞丂业丛丕丒丐丙且() { }

}
