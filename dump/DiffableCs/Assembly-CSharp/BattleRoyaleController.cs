//Type is in global namespace

internal sealed class BattleRoyaleController : MonoBehaviour, 丌三业丗丞与丕下丅
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<KeyValuePair`2<String, 丆不一专万丒下上丅>, String> <>9__84_0; //Field offset: 0x8
		public static Func<KeyValuePair`2<String, 丆不一专万丒下上丅>, Boolean> <>9__84_3; //Field offset: 0x10
		public static Func<KeyValuePair`2<String, 丆不一专万丒下上丅>, String> <>9__86_0; //Field offset: 0x18
		public static Func<String, Boolean> <>9__86_1; //Field offset: 0x20

		private static <>c() { }

		public <>c() { }

		internal bool 万丌丗上丒下丏且丄(KeyValuePair<String, 丆不一专万丒下上丅> z) { }

		internal string 专不丘万业专丈丒一(KeyValuePair<String, 丆不一专万丒下上丅> x) { }

		internal bool 专丒丘丙丒且一丒与(string x) { }

		internal string 丞丏万上且丁专业丒(KeyValuePair<String, 丆不一专万丒下上丅> x) { }

	}

	[CompilerGenerated]
	private sealed class 不上且丁丐丑一丁丛
	{
		public string x; //Field offset: 0x10

		public 不上且丁丐丑一丁丛() { }

		internal bool 丙七专丕与一业丏业(KeyValuePair<String, 丆不一专万丒下上丅> y) { }

	}

	[CompilerGenerated]
	private sealed class 专丒丄丘七七丛下下
	{
		public string playerSquadId; //Field offset: 0x10
		public bool amIDead; //Field offset: 0x18

		public 专丒丄丘七七丛下下() { }

		internal bool 业七万丘丅不丒东丘(丆不一专万丒下上丅 x) { }

		internal bool 丟丌丗丅丞三丂丂世(丆不一专万丒下上丅 x) { }

	}

	internal enum 且丒丁且三丗三上专 : int
	{
		None = 0,
		Closed = 1,
	}

	private const bool 丒丒丌丟东丕丛丗七; //Field offset: 0x0
	internal const int 丙且七丛丄丕且丕丑; //Field offset: 0x0
	private static BattleRoyaleController 丛丗丝丌丒专丘丏丂; //Field offset: 0x0
	internal static float 万上丏业七上不丒三; //Field offset: 0x8
	internal static float 一丂丕业下丁丌丂下; //Field offset: 0xC
	internal static float 丞丅不丐一丙三丞丑; //Field offset: 0x10
	internal static float 丞丞丝丙丌丟丘丛三; //Field offset: 0x14
	internal static float 丘丐丝丈丄丘丙丒丂; //Field offset: 0x18
	[SerializeField]
	private AudioClip killZoneStartMovesAudioClip; //Field offset: 0x20
	[SerializeField]
	private AudioClip safeZoneStartMovesAudioClip; //Field offset: 0x28
	public SafeZonesController safeZones; //Field offset: 0x30
	public Bounds mapBounds; //Field offset: 0x38
	public bool isStartGame; //Field offset: 0x50
	public bool isStartTimer; //Field offset: 0x51
	public bool isStartGameInitialized; //Field offset: 0x52
	public string roomConnectedName; //Field offset: 0x58
	public bool theEnd; //Field offset: 0x60
	public bool isRunPlayer; //Field offset: 0x61
	public float startTimer; //Field offset: 0x64
	private float 世不丙丞丆丗丅三丈; //Field offset: 0x68
	private float 一与丑业且丄业丝丗; //Field offset: 0x6C
	private bool 丗丕丛世丐丁与丂万; //Field offset: 0x70
	public float startZoneTimeShow; //Field offset: 0x74
	public float startZoneTimeStay; //Field offset: 0x78
	public bool playerDead; //Field offset: 0x7C
	private Vector3[] 且丅丛丐丗丈丑丐丟; //Field offset: 0x80
	[HideInInspector]
	public float timeInGame; //Field offset: 0x88
	private float 下丟且丒东专丙业丈; //Field offset: 0x8C
	private 丗丌丒上专东丐与丝 七一丞一丏丟丟三丛; //Field offset: 0x90
	public int minCountPlayer; //Field offset: 0x98
	public bool isEnd; //Field offset: 0x9C
	public bool isDraw; //Field offset: 0x9D
	private int 丗丕一七丌一三丝上; //Field offset: 0xA0
	public bool fadeMusic; //Field offset: 0xA4
	private bool 丝丝丞丞丑下丑一丏; //Field offset: 0xA5
	[HideInInspector]
	public PhotonView photonView; //Field offset: 0xA8
	internal Dictionary<String, 丆不一专万丒下上丅> 丝且丂丒丛不丕业下; //Field offset: 0xB0
	public Transform shutle; //Field offset: 0xB8
	public Transform[] shutlePaths; //Field offset: 0xC0
	public Transform tutorialShuttlePath; //Field offset: 0xC8
	private int 丌万丌世丟丌丅丏丝; //Field offset: 0xD0
	public float timeFlyShutle; //Field offset: 0xD4
	public Vector3 startPathPoint; //Field offset: 0xD8
	public Vector3 endPathPoint; //Field offset: 0xE4
	private string 丞七业下世丙丞丛不; //Field offset: 0xF0
	private string 一且丒丙丂东三不不; //Field offset: 0xF8
	private string 丝丅丛丐丕东丅不万; //Field offset: 0x100
	private string 东专三丝上不丄丈丛; //Field offset: 0x108
	private bool 丂且丆与丐丞下丁丁; //Field offset: 0x110
	private bool 且丕专丄东丁丅丅上; //Field offset: 0x111
	private float 万世且丟丛三东丙丌; //Field offset: 0x114
	private bool 丌丐一丘丕且丁丐丈; //Field offset: 0x118
	private bool 万专丕下三丛丄业业; //Field offset: 0x119
	[SerializeField]
	private float backgroundMusicOffPlayerPositionY; //Field offset: 0x11C
	[Header("Партикл тучи над игроком")]
	[SerializeField]
	private GameObject _outOfZoneParticles; //Field offset: 0x120
	internal bool 一业丆与丁万丙丈丞; //Field offset: 0x128
	internal bool 丟不下三丆丆东下丏; //Field offset: 0x129
	[Space(10)]
	public string mySquadID; //Field offset: 0x130
	[SerializeField]
	internal List<NetworkStartTable> mySquad; //Field offset: 0x138
	public HashSet<String> squadsIDs; //Field offset: 0x140
	public bool squadMode; //Field offset: 0x148
	public bool notAloneInMatch; //Field offset: 0x149
	public Transform road; //Field offset: 0x150
	public Vector3 initPosRoad; //Field offset: 0x158
	public float deltaPosRoadInFly; //Field offset: 0x164
	public float markersRaysDisableDistance; //Field offset: 0x168
	public float markersRaysStartDisableDistance; //Field offset: 0x16C
	public float markersRingsDisableDistance; //Field offset: 0x170
	public float markersRingsStartDisableDistance; //Field offset: 0x174
	public Dictionary<String, Int32> SquadPlaces; //Field offset: 0x178
	internal bool 丁专丕一丁丒丘丈丞; //Field offset: 0x180
	private HashSet<String> 专丌丐丕专丙东丂丕; //Field offset: 0x188
	[SerializeField]
	internal List<业丒丕一丝丐丄丝丆> squadInfo; //Field offset: 0x190
	private Dictionary<String, List`1<Int32>> 丄丑丗丆与丟丞丟丗; //Field offset: 0x198
	private WorldPosIndicationItem_RoyaleSquad[] 下业丏丞丌且丑丑丛; //Field offset: 0x1A0

	internal static int 丆丝不不丁上丄一丈
	{
		internal get { } //Length: 386
	}

	public int 丈丒与丂丝与丗三万
	{
		 get { } //Length: 406
	}

	public GameObject 上丘丞三七丈丕丗丏
	{
		 get { } //Length: 8
	}

	internal static BattleRoyaleController 丑一三丏不丞上丅万
	{
		internal get { } //Length: 78
	}

	public int 丑不丝不丛丛专一丌
	{
		 get { } //Length: 520
	}

	internal bool 世丑丄丂下万丄丞丑
	{
		internal get { } //Length: 12
	}

	public 且丒丁且三丗三上专 业且丕丙三丕丁丝丒
	{
		 get { } //Length: 260
		 set { } //Length: 259
	}

	internal static double 业丙丛世丟丟丒丅与
	{
		internal get { } //Length: 387
		internal set { } //Length: 379
	}

	internal 丗丌丒上专东丐与丝 丛专上丕七业七丒丗
	{
		internal get { } //Length: 8
	}

	private static BattleRoyaleController() { }

	public BattleRoyaleController() { }

	private void Awake() { }

	public int get_DeadSquadsCount() { }

	public GameObject get_OutOfZoneParticles() { }

	public 且丒丁且三丗三上专 get_roomStatus() { }

	public int get_TotalSquadsCount() { }

	public int GetAlivePlayerCount() { }

	public int GetPlayerCountInMatch() { }

	private void LateUpdate() { }

	private void OnDestroy() { }

	private void OnDisable() { }

	public override bool OnEventFired(byte 东三丑丗丟丟丑丘与, Object[] 丐丂丑丁且上一三丟) { }

	public void OnPlayerRespawn() { }

	public void set_roomStatus(且丒丁且三丗三上专 丞丟丙丅下万丒丙七) { }

	private void Update() { }

	public void UpdatePlayerScores() { }

	internal 丗丌丒上专东丐与丝 丁一丟丗不丕东丝丛() { }

	private void 丂专丘一丘丂三丟三() { }

	internal void 七七丙丘丏丛一业下(float 丄专丛丗与与丒丌丁) { }

	private void 七专七三一不丆三丞() { }

	internal bool 丅丆丅丐专丐世丛丗() { }

	private Color 丆丄东万丆三东丟三(int 丆七丟丄丁丝丕丕丌) { }

	[CompilerGenerated]
	private bool 丈丗丝丑丒丒丞丅丄(string 丛丟丆丅丆丞丟丗丁) { }

	private void 三上丒七丐丈下东世() { }

	private void 三丟丑世业丐丈丞丙() { }

	internal void 上与万丂丑丝丟丄丐(NetworkStartTable 丅丙丅丑上丂东丑丝) { }

	internal static int 上丙丙丄丌业丞丛丗() { }

	internal static float 下三丝与不丅且丟丘(int 丞丄丆丌且丂下丞万) { }

	internal void 下丙一一丛东丑三丗() { }

	internal static BattleRoyaleController 丌丗丆丌不丑丝世下() { }

	private void 不丙丗丅丂万丕丁丆(NetworkStartTable 一丐丈世丐世丙丙一) { }

	private void 与与上一东不丈丞丆() { }

	[CompilerGenerated]
	private bool 与丐且一与与丛丕丟(Transform 丛丟丆丅丆丞丟丗丁) { }

	internal void 丏与丄万丘三万丌丈(int 业丏丁丆上三丌三丁) { }

	internal void 丏丝丛丂丕且丟下三() { }

	internal void 丏丞丈且丄丘一一丛(bool 万三业业下与万丄丛) { }

	private void 丑丘一业丒丒上丝万() { }

	internal static int 丒丒丕丘丈丙丑一与(int 丞丄丆丌且丂下丞万) { }

	internal void 专下东丛丛丛丌丞丌(PlayerBotInstance 丐丂与三三三且丐七) { }

	private int 专丙下丘一丏丑丒丛(NetworkStartTable 一丐丈世丐世丙丙一) { }

	private void 丕专丝丏三东且丈三(bool 不一丂上丛丅丕与专 = false) { }

	internal static double 丕东且丕丞专万丏丞() { }

	private void 世丐万世一不不与丌(丐下丏丘三丙上三三 上丄丈丁丘丗丐丗丅) { }

	internal void 丙丗丞丅且丈丝上与() { }

	internal bool 业一丛丈丘丒业三七(string 丝与丝万丕不丟丟一) { }

	internal static void 业东三且丌东丛丆丂(double 丞丟丙丅下万丒丙七) { }

	private void 东与丆与且丆丕丝丁() { }

	private void 丝七且下三丐不丅业() { }

	private void 丞万东万丘三东丞丑() { }

	internal int 丟万丗万丄一丝与丆() { }

	private void 丟丙且业不丞丑七丙(丐下丏丘三丙上三三 一丐丈世丐世丙丙一, string 丑丌且一不丁丈丏专) { }

	internal void 丟东丞丙与一丅上丑(PlayerBotInstance 丌丂丌一丏下丆专丑) { }

}
