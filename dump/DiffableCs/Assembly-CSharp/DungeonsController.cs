//Type is in global namespace

internal sealed class DungeonsController : VTableHolder, 丌三业丗丞与丕下丅
{
	public enum 丁下丙丈丅丟丅丄上 : int
	{
		KillBoss = 0,
		GetKey = 1,
		DestroyGenerator = 2,
		GetFlask = 3,
	}

	public enum 专丑丄一且不丝丆丁 : int
	{
		SquadMember = 0,
		Boss = 1,
		Key = 2,
		Door = 3,
		Hive = 4,
		Stone = 5,
		Altar = 6,
	}

	internal enum 且丒丁且三丗三上专 : int
	{
		None = 0,
		WaitPlayers = 1,
		PrepareTimer = 2,
		InGame = 3,
		Finished = 4,
	}

	internal static int 丝东丌丟丕丏一丗与; //Field offset: 0x0
	private const int 万丌丁丞丈丗丂业业; //Field offset: 0x0
	private const float 与业丙丆丕丕万与丛; //Field offset: 0x0
	private const float 业丏丝不业丆上丌丝; //Field offset: 0x0
	internal static int 丑丟丆三丝丒丌与专; //Field offset: 0x4
	internal static DungeonsController 上业三三专丝世业世; //Field offset: 0x8
	internal static bool 丒丒不丌丝丑丘三下; //Field offset: 0x10
	private static string 丞丘丌专丑上丕下丐; //Field offset: 0x18
	private static readonly string 丏丑东下丝丈丗丝丒; //Field offset: 0x20
	[CompilerGenerated]
	private static Action<丐下丏丘三丙上三三> 万万上丁丙丒且丄丂; //Field offset: 0x28
	[CompilerGenerated]
	private static Action 丞万东专丒丌丏丕与; //Field offset: 0x30
	[CompilerGenerated]
	private static Action<丐下丏丘三丙上三三> 丟丅七丌世丒世丁丅; //Field offset: 0x38
	[CompilerGenerated]
	private static Action<丐下丏丘三丙上三三> 业世丟七丒不丗丌丑; //Field offset: 0x40
	[CompilerGenerated]
	private static Action 业丄丗三丞丞丏与业; //Field offset: 0x48
	private Nullable<丙东三丙丁七丂专丏> 专丏丕下丒三丂东万; //Field offset: 0x30
	[丆丁丟三七世业业丝]
	public 且丒丁且三丗三上专 roomStatus; //Field offset: 0x38
	[丆丁丟三七世业业丝]
	public 且丒丁且三丗三上专 lastRoomStatus; //Field offset: 0x3C
	private bool 丛且丝丅丑上丂东与; //Field offset: 0x40
	private float 丂东世丕且一丞丁丈; //Field offset: 0x44
	private PhotonView 世丄与丛丌丑且世业; //Field offset: 0x48
	[SerializeField]
	internal List<NetworkStartTable> team; //Field offset: 0x50
	internal List<NetworkStartTable> 丞丟丘丏丈七丂且丒; //Field offset: 0x58
	public List<丐下丏丘三丙上三三> connectingTeam; //Field offset: 0x60
	private List<丐下丏丘三丙上三三> 下上不丈丐丄丅丅丌; //Field offset: 0x68
	public bool playerStarted; //Field offset: 0x70
	public bool matchStarted; //Field offset: 0x71
	public bool goInterfaceShowed; //Field offset: 0x72
	private float 与丑丈丐一丝丗丘丘; //Field offset: 0x74
	private float 丝世不下丛丕丁丂丏; //Field offset: 0x78
	private float 万丟丂丌丕东丈七东; //Field offset: 0x7C
	internal List<DungeonSpawnPoint> 丗东丑丟丑丟丅丗丄; //Field offset: 0x80
	public DungeonsPlayerPoints playerPoints; //Field offset: 0x88
	private bool 丂七业丈丞上丆与丂; //Field offset: 0x90
	internal bool 世七七丂丙丙丂世且; //Field offset: 0x91
	public Dictionary<Int32, 万丂丞丝丑丕丐丘丅> connectingPlayerCharacters; //Field offset: 0x98
	public Dictionary<Int32, 万丂丞丝丑丕丐丘丅> connectingPlayerCharactersBuffer; //Field offset: 0xA0
	private 不世下丈一丅不丐一 东丒丆丆世丄丕丘丙; //Field offset: 0xA8
	[SerializeField]
	internal List<业丒丕一丝丐丄丝丆> squadInfo; //Field offset: 0xB0
	private WorldPosIndicationItem_Distanced[] 下业丏丞丌且丑丑丛; //Field offset: 0xB8
	internal bool 丑丁丗下东七丒丘丕; //Field offset: 0xC0
	private int 东下丁上丞丂丘丁一; //Field offset: 0xC4
	private int 丂丅丝与七且丑专丙; //Field offset: 0xC8
	[SerializeField]
	private List<BonuseWithWeight> _listBonuseWithWeight; //Field offset: 0xD0
	internal Dictionary<且丂丄且丈丂丂丆丒, Single> 万丐七丆业一丅七专; //Field offset: 0xD8
	public float lifeTimeBonuse; //Field offset: 0xE0
	private bool 一业丆与丁万丙丈丞; //Field offset: 0xE4

	internal static event Action<丐下丏丘三丙上三三> 万万上丁丙丒且丄丂
	{
		[CompilerGenerated]
		internal add { } //Length: 261
		[CompilerGenerated]
		internal remove { } //Length: 261
	}

	internal static event Action 业丄丗三丞丞丏与业
	{
		[CompilerGenerated]
		internal add { } //Length: 242
		[CompilerGenerated]
		internal remove { } //Length: 242
	}

	internal static event Action<丐下丏丘三丙上三三> 业世丟七丒不丗丌丑
	{
		[CompilerGenerated]
		internal add { } //Length: 261
		[CompilerGenerated]
		internal remove { } //Length: 261
	}

	internal static event Action 丞万东专丒丌丏丕与
	{
		[CompilerGenerated]
		internal add { } //Length: 242
		[CompilerGenerated]
		internal remove { } //Length: 242
	}

	internal static event Action<丐下丏丘三丙上三三> 丟丅七丌世丒世丁丅
	{
		[CompilerGenerated]
		internal add { } //Length: 261
		[CompilerGenerated]
		internal remove { } //Length: 261
	}

	public float 丁上丙丌不业丆丒丗
	{
		 get { } //Length: 6
	}

	public bool 丆一丈东丟丛丘丘丆
	{
		 get { } //Length: 64
	}

	internal static bool 丆丄三丁丒丑下丂丂
	{
		internal get { } //Length: 388
	}

	internal static int 丆丝不不丁上丄一丈
	{
		internal get { } //Length: 386
	}

	public 丙东三丙丁七丂专丏 万丕丘与丂丑丐丞世
	{
		 get { } //Length: 396
	}

	private static int 三丐世上业丝三世世
	{
		private get { } //Length: 102
	}

	internal static float 上东丏丟上丆东万丄
	{
		internal get { } //Length: 524
	}

	public bool 丌丁且丕业专三丟且
	{
		 get { } //Length: 67
	}

	internal static float 丏丆万丟丗与丄丆下
	{
		internal get { } //Length: 83
	}

	internal static int 丏丈世丟丑丑丟丅上
	{
		internal get { } //Length: 398
	}

	internal static float 丒丈丙七上专丈丂丑
	{
		internal get { } //Length: 524
	}

	public 且丒丁且三丗三上专 专世丅一不丘上丏世
	{
		 get { } //Length: 260
		 set { } //Length: 478
	}

	public float 专世丗世世丙且丄丝
	{
		 get { } //Length: 83
	}

	public float 且丈不丟上丞丙丈丆
	{
		 get { } //Length: 83
	}

	internal float 且丑不丄丐丑丝丝丕
	{
		internal get { } //Length: 83
	}

	internal static int 丙丏与与丄丐丈七万
	{
		internal get { } //Length: 398
	}

	internal static float 东丐且三丆丟不丛与
	{
		internal get { } //Length: 438
	}

	internal static float 东丟丕七丄不万丕丂
	{
		internal get { } //Length: 438
	}

	private static DungeonsController() { }

	internal DungeonsController() { }

	private void Awake() { }

	public bool CheckForEndRound() { }

	public void DestroyMyPlayer() { }

	public bool get_canPause() { }

	public 丙东三丙丁七丂专丏 get_dungeonDifficulty() { }

	public bool get_isMaster() { }

	public float get_mobModuleDPSMultiplier() { }

	public float get_mobPlayerResistMultiplier() { }

	public 且丒丁且三丗三上专 get_roomStatusGlobal() { }

	public float get_timeLeft() { }

	public 万丂丞丝丑丕丐丘丅 GetCharacterForConnectingPlayer(丐下丏丘三丙上三三 一丐丈世丐世丙丙一) { }

	public 万丂丞丝丑丕丐丘丅 GetCharacterForConnectingPlayerNotCreate(丐下丏丘三丙上三三 一丐丈世丐世丙丙一) { }

	private void LateUpdate() { }

	private void OnDestroy() { }

	public override bool OnEventFired(byte 丌世七业丅丏丞丄丘, Object[] 丐丂丑丁且上一三丟) { }

	private void OnMasterClientSwitched(丐下丏丘三丙上三三 一丐丈世丐世丙丙一) { }

	private void OnPhotonCustomRoomPropertiesChanged(Hashtable 丅丙丅丑上丂东丑丝) { }

	private void OnPhotonPlayerConnected(丐下丏丘三丙上三三 一丐丈世丐世丙丙一) { }

	private void OnPhotonPlayerDisconnected(丐下丏丘三丙上三三 一丐丈世丐世丙丙一) { }

	public void set_roomStatusGlobal(且丒丁且三丗三上专 丞丟丙丅下万丒丙七) { }

	private void Start() { }

	private void Update() { }

	internal static float 一丂丐丈三丆丒丂专() { }

	internal static float 丁丛丘丏丐丞丅丝世() { }

	[CompilerGenerated]
	internal static void 丂丂丑丛丏丄丕丒丈(Action<丐下丏丘三丙上三三> 丞丟丙丅下万丒丙七) { }

	internal void 七一不丝与业丒丌丙(丄丒丙不丞丁丆丅丗 与不丄专三上专丞业) { }

	internal static void 七丗且丝三不丈丄丄(int 三丝丅丝丘丄丗丈丒, bool 丝丁上丆丛一世丘丆 = false) { }

	internal static int 七丘不丗丙三丂丌丘() { }

	private void 七丛业万丒业丏万丅(int 丄七丟丐丏丄丄且业) { }

	internal void 丅丆丈丐万丘下丝丘(float 丆万七丌下且东丑丅) { }

	internal float 丅不丟上丈丟丕丆丏() { }

	internal void 丅专丑丒上一三丏丄(float 业丏丝不业丆上丌丝) { }

	private Color 丆丄东万丆三东丟三(int 丆七丟丄丁丝丕丕丌) { }

	[CompilerGenerated]
	internal static void 丆丗丞丂万不丌与三(Action<丐下丏丘三丙上三三> 丞丟丙丅下万丒丙七) { }

	private void 丆世不丝上丞世丄业() { }

	[CompilerGenerated]
	internal static void 丆丛丄丄与丏丞丁丑(Action 丞丟丙丅下万丒丙七) { }

	internal static int 万不丆丌丛丙且下专() { }

	private void 丈且丟上下丅丑丕丕() { }

	private void 三丆丆丒专丅丑东丌(int 丑丝东不且丂七且丞, int 三丄丛丛丌丂三丂丏) { }

	internal void 三不与丁与丑丙丛丝() { }

	[CompilerGenerated]
	internal static void 三与七不万下且丆丒(Action 丞丟丙丅下万丒丙七) { }

	[CompilerGenerated]
	internal static void 三丙丁丈丒丛世业丏(Action<丐下丏丘三丙上三三> 丞丟丙丅下万丒丙七) { }

	internal static float 上丒丁丒丞丏丌业丝(丙东三丙丁七丂专丏 丕丏下不丂万三丏与) { }

	internal static int 上丙丙丄丌业丞丛丗() { }

	private void 下丗丕七七丛下丘丏() { }

	internal void 丌丘丆专七丈专丙丞(float 丄与三丟丙丄三丝丕) { }

	private void 不丄三专丐丄丑丅专() { }

	[CompilerGenerated]
	internal static void 不丅丈丗三丞丒丆丌(Action<丐下丏丘三丙上三三> 丞丟丙丅下万丒丙七) { }

	internal static void 不丙丝丙与丒上七丂() { }

	internal static float 丏丂不专且丂丛丂世() { }

	[CompilerGenerated]
	internal static void 丏丒丛丄丁三丐丑三(Action 丞丟丙丅下万丒丙七) { }

	[CompilerGenerated]
	internal static void 丐与丏丅专丛丒丗丑(Action 丞丟丙丅下万丒丙七) { }

	internal static void 丐丕业丈下一且丙丒() { }

	internal static float 丑丕丞丂丕丟丆丟丒(丙东三丙丁七丂专丏 丕丏下不丂万三丏与) { }

	internal static float 丒丂丘上丑丞业万万() { }

	private bool 丒七下丈丆丑丌丒丌() { }

	internal void 专三丒丛丞丗不丅丏(float 丞万下上丒七丅丒丒) { }

	private void 丗不下丙且丄一不丏() { }

	private void 丗丗丆丁丟丛上东世() { }

	private void 且丟丞万丟上丘世三() { }

	private void 丕丁业专丕丄丝与上(float 业丏丝不业丆上丌丝) { }

	[CompilerGenerated]
	internal static void 丕业丆丄丘不丆七丞(Action<丐下丏丘三丙上三三> 丞丟丙丅下万丒丙七) { }

	internal static void 丕丟专丏丆丒丈丛上(string 丁丑上丌下专丈一丆) { }

	private void 世三三丗三丌丘且丕() { }

	private void 世丌专上丐东与丗丄(int 丄七丟丐丏丄丄且业) { }

	private void 世与丆丑丐丑专与丏() { }

	internal static bool 丘丏下一丑七不不三() { }

	private void 丙一专与丒丁上下丘() { }

	private void 业丒丆下丑万七业下(bool 业丆万业专与一且丗) { }

	internal static Texture 业丗东丄万世丂上业(专丑丄一且不丝丆丁 丕丙丆丁与三万东万) { }

	private void 东丗七且丗丙丅东丂(且丒丁且三丗三上专 上丌丗不丏业丙且丂) { }

	private void 丝七且下三丐不丅业() { }

	internal static float 丝丛上丞丘与世不丄() { }

	[CompilerGenerated]
	internal static void 丞丄一七丞丒丟七且(Action<丐下丏丘三丙上三三> 丞丟丙丅下万丒丙七) { }

	private static int 丞且七且上七世上丅() { }

	private void 丟丄万不丕丅丄丙丝() { }

	internal static void 丟丌七丙丘丁七丞不(int 三丝丅丝丘丄丗丈丒, int 丒丕三丗七且丑丄且) { }

}
