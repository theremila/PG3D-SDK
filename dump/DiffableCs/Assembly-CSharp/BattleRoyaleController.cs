//Type is in global namespace

internal sealed class BattleRoyaleController : MonoBehaviour, 三上丏丆东丙下丂丐
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<KeyValuePair`2<String, 丟一丌业丒三东七业>, String> <>9__84_0; //Field offset: 0x8
		public static Func<KeyValuePair`2<String, 丟一丌业丒三东七业>, Boolean> <>9__84_3; //Field offset: 0x10
		public static Func<KeyValuePair`2<String, 丟一丌业丒三东七业>, String> <>9__86_0; //Field offset: 0x18
		public static Func<String, Boolean> <>9__86_1; //Field offset: 0x20

		private static <>c() { }

		public <>c() { }

		internal string 上一丏世丙东丞丘不(KeyValuePair<String, 丟一丌业丒三东七业> x) { }

		internal string 下与丟与万东丞丏丛(KeyValuePair<String, 丟一丌业丒三东七业> x) { }

		internal bool 丗丛丕丂一三一丛上(string x) { }

		internal bool 丟业专丘七丂丏东且(KeyValuePair<String, 丟一丌业丒三东七业> z) { }

	}

	[CompilerGenerated]
	private sealed class 丈业丞丈与丞丗一丌
	{
		public string x; //Field offset: 0x10

		public 丈业丞丈与丞丗一丌() { }

		internal bool 丆丂丛丗七丙世丈丙(KeyValuePair<String, 丟一丌业丒三东七业> y) { }

	}

	internal enum 三下丕丐丙丅七下下 : int
	{
		None = 0,
		Closed = 1,
	}

	[CompilerGenerated]
	private sealed class 丘三丐丛不丒与与丏
	{
		public string playerSquadId; //Field offset: 0x10
		public bool amIDead; //Field offset: 0x18

		public 丘三丐丛不丒与与丏() { }

		internal bool 丈丌丙丈七专丏世丘(丟一丌业丒三东七业 x) { }

		internal bool 业丄丐万丙世丐丄丄(丟一丌业丒三东七业 x) { }

	}

	private const bool 丐丏丏丐丟丒丕七东; //Field offset: 0x0
	internal const int 丂丌丝业万世丄丅三; //Field offset: 0x0
	private static BattleRoyaleController 丑丝丈下下下丁丗丒; //Field offset: 0x0
	internal static float 丗一丐丏专丗丏丕不; //Field offset: 0x8
	internal static float 丞丈一上丛且上一丒; //Field offset: 0xC
	internal static float 丆丄丅丄不下丈且丒; //Field offset: 0x10
	internal static float 丗七丂下丘与一丁丘; //Field offset: 0x14
	internal static float 七丐专丞丂一丗与丑; //Field offset: 0x18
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
	private float 丞丅丞丏下丙丞东丌; //Field offset: 0x68
	private float 丁丈世下不丒丝丝且; //Field offset: 0x6C
	private bool 且丗丏专丏丙丒丕万; //Field offset: 0x70
	public float startZoneTimeShow; //Field offset: 0x74
	public float startZoneTimeStay; //Field offset: 0x78
	public bool playerDead; //Field offset: 0x7C
	private Vector3[] 丅七丁丌丙丗上丌三; //Field offset: 0x80
	[HideInInspector]
	public float timeInGame; //Field offset: 0x88
	private float 丈七与丄丐丞丄丙丆; //Field offset: 0x8C
	private 丆丙丅丙丒丄万不丑 下下丄丝丗丆丌三万; //Field offset: 0x90
	public int minCountPlayer; //Field offset: 0x98
	public bool isEnd; //Field offset: 0x9C
	public bool isDraw; //Field offset: 0x9D
	private int 万丒丐丘三丌丏丙丂; //Field offset: 0xA0
	public bool fadeMusic; //Field offset: 0xA4
	private bool 丈业丏专世丘七业丑; //Field offset: 0xA5
	[HideInInspector]
	public PhotonView photonView; //Field offset: 0xA8
	internal Dictionary<String, 丟一丌业丒三东七业> 下专丒丅与且丈丅丈; //Field offset: 0xB0
	public Transform shutle; //Field offset: 0xB8
	public Transform[] shutlePaths; //Field offset: 0xC0
	public Transform tutorialShuttlePath; //Field offset: 0xC8
	private int 且丏丙七丐丘丂丗上; //Field offset: 0xD0
	public float timeFlyShutle; //Field offset: 0xD4
	public Vector3 startPathPoint; //Field offset: 0xD8
	public Vector3 endPathPoint; //Field offset: 0xE4
	private string 东丑三丐丆丅丒丏且; //Field offset: 0xF0
	private string 丐丆丂世丄丘下丁丞; //Field offset: 0xF8
	private string 一丌丒下七丙且丘七; //Field offset: 0x100
	private string 丂一万专丒专丏丒丞; //Field offset: 0x108
	private bool 丛丈业三且丕丂丁丛; //Field offset: 0x110
	private bool 丟业三丅丒丙七丂丌; //Field offset: 0x111
	private float 丈丏世丐丂丌不业专; //Field offset: 0x114
	private bool 丐下与上东与一专丘; //Field offset: 0x118
	private bool 且且下东三丌一一丐; //Field offset: 0x119
	[SerializeField]
	private float backgroundMusicOffPlayerPositionY; //Field offset: 0x11C
	[Header("Партикл тучи над игроком")]
	[SerializeField]
	private GameObject _outOfZoneParticles; //Field offset: 0x120
	internal bool 三三丕丝且丝丂七且; //Field offset: 0x128
	internal bool 与丝不专且业万业丄; //Field offset: 0x129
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
	internal bool 上一丄丑丈丏三不丕; //Field offset: 0x180
	private HashSet<String> 丂上丛不且下丒丆丏; //Field offset: 0x188
	[SerializeField]
	internal List<丂世东且上丝丆一不> squadInfo; //Field offset: 0x190
	private Dictionary<String, List`1<Int32>> 万丅一丙业东业下丈; //Field offset: 0x198
	private WorldPosIndicationItem_RoyaleSquad[] 丞且丅专丟丏不业丁; //Field offset: 0x1A0

	public GameObject 一下丙丛三不丙世三
	{
		 get { } //Length: 8
	}

	public int 丆丐丞丌丙下世丙世
	{
		 get { } //Length: 520
	}

	internal static double 丌丆丅丛丑丆丛世丏
	{
		internal get { } //Length: 387
		internal set { } //Length: 379
	}

	internal 丆丙丅丙丒丄万不丑 不丅丈丄东世下一不
	{
		internal get { } //Length: 8
	}

	internal static int 不世世丙丅丄丄丄丅
	{
		internal get { } //Length: 386
	}

	public int 丏东专丛丟丟丐三丒
	{
		 get { } //Length: 406
	}

	internal static BattleRoyaleController 丒丘丆丒丟丕万东东
	{
		internal get { } //Length: 78
	}

	internal bool 丘丞丞世上专东三业
	{
		internal get { } //Length: 12
	}

	public 三下丕丐丙丅七下下 东丗丝丛七东丑七丌
	{
		 get { } //Length: 260
		 set { } //Length: 259
	}

	private static BattleRoyaleController() { }

	public BattleRoyaleController() { }

	private void Awake() { }

	public int get_DeadSquadsCount() { }

	public GameObject get_OutOfZoneParticles() { }

	public 三下丕丐丙丅七下下 get_roomStatus() { }

	public int get_TotalSquadsCount() { }

	public int GetAlivePlayerCount() { }

	public int GetPlayerCountInMatch() { }

	private void LateUpdate() { }

	private void OnDestroy() { }

	private void OnDisable() { }

	public override bool OnEventFired(byte 丏丛七专三丕丆世一, Object[] 丌丗与丈丂下丂丛七) { }

	public void OnPlayerRespawn() { }

	public void set_roomStatus(三下丕丐丙丅七下下 丞丟丟上七丗不下丐) { }

	private void Update() { }

	public void UpdatePlayerScores() { }

	internal int 一下丌丁七丈丏七丌() { }

	private void 丁丌丂专上丘丁丝丐() { }

	private void 丁丌丌世丄丆上丈世() { }

	private void 丁丙专丞丒丝丂丁与(NetworkStartTable 丝丆丈丌丟丄丑下丌) { }

	internal void 丁业七丗上丒与丘丘(bool 专丝专且丈且丝丞与) { }

	internal static float 丂丁业丕不一丘丄下(int 丈东丙上丐丏丈丞丒) { }

	internal static void 七丄丒丒世上丟三丒(double 丞丟丟上七丗不下丐) { }

	private void 丅丝与丅世专丈且上() { }

	internal void 丆丏不不丐万七丌与(NetworkStartTable 上不丝三丟丟上丟业) { }

	internal void 上丈丆丞且下丈世丒(int 业丗丑丟丐丂丗丁丄) { }

	private void 上丘丐丝不丆三世丐(bool 丟业一业丂万丁丈下 = false) { }

	private void 下万丅上专丛丅丛一() { }

	internal bool 下丐丂丐下专一上丌() { }

	internal void 下丘丑丒丈丛世丈丆() { }

	private void 丌丑丟东丂上上世丒() { }

	private void 不不丙丆业丅丌丅上() { }

	internal static int 不丏丂东丙丂丙丆丐() { }

	private void 不丏丐业丄丈专丏丌() { }

	internal void 不丞丆不东丘三丁一(float 丝丈丗丑丆丐丏丅世) { }

	internal void 与且丁丐上业丒业丂() { }

	internal static double 丏七丝不丏东丅丟七() { }

	private void 丑七丕丌丁东丙丈丛(丆与丘万丌丒丒丌丁 丝丆丈丌丟丄丑下丌, string 七丌且丞丟与丁丕丗) { }

	internal static BattleRoyaleController 丑下与丕一丈丅丁丛() { }

	private void 丒丅七丅丄且上且专(丆与丘万丌丒丒丌丁 丝丌七且丟不丕丄丝) { }

	[CompilerGenerated]
	private bool 丒丞丕三一丄下丐丘(Transform 丈丞丗丞丞丂世丆丒) { }

	private void 且东与七丅丝丁与上() { }

	internal 丆丙丅丙丒丄万不丑 丕丒一丙丁下专丆丈() { }

	internal void 丕业丟上与丐丙丏三() { }

	private int 世丟一丞丕七丏丝丁(NetworkStartTable 丝丆丈丌丟丄丑下丌) { }

	[CompilerGenerated]
	private bool 丙丏丕丗丛东且与丙(string 丈丞丗丞丞丂世丆丒) { }

	private void 业丌东丂丁丆业丄丑() { }

	internal void 业且丗丟丌丐丝三业(PlayerBotInstance 丄丟丙与丘丝丙丝丝) { }

	internal static int 丛丅丂丝丙丒世下丑(int 丈东丙上丐丏丈丞丒) { }

	internal void 丛丏一丕丌下专丟丏(PlayerBotInstance 丅七丕下丈丅世丝世) { }

	private Color 丛丒丌丝丌丛东专丘(int 不丕万世丁丂万世专) { }

	internal bool 丝七且丈丐专丂万丘(string 不丘丛丑丙三下丁丆) { }

}
