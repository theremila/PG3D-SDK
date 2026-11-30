//Type is in global namespace

internal sealed class SiegeController : MonoBehaviour, 三上丏丆东丙下丂丐
{
	internal class 万业丒丄丞且丒丄与
	{
		private float 丄东丙丅世丌丅丘丆; //Field offset: 0x10
		public int 丄丏东丞丙世东丐三; //Field offset: 0x14
		public bool 东丞丆业丒东七丑丒; //Field offset: 0x18
		public bool 丆不丅丄丕丏丐丙专; //Field offset: 0x19
		public float 七专丐丒丆专丙三万; //Field offset: 0x1C
		public float 下丈不与丁不专丝丑; //Field offset: 0x20
		public String[] 丐世丕丂丈丙上业专; //Field offset: 0x28
		public string 东万不丙丙丅丈上与; //Field offset: 0x30
		public Texture 丈七与丏丁丞丘万世; //Field offset: 0x38

		public 万业丒丄丞且丒丄与(String[] 丐世丕丂丈丙上业专) { }

		internal void 七丟专丝七丅丕业丟(NetworkStartTable 上不丝三丟丟上丟业) { }

		public void 丙万丞丝丑专丏世丛() { }

		internal bool 东三丂丟丘丂丐丈与(NetworkStartTable 上不丝三丟丟上丟业) { }

	}

	internal enum 三下丕丐丙丅七下下 : int
	{
		None = 0,
		WaitOtherClan = 1,
		WaitClanMembers = 2,
		StartDefend = 3,
		Defend = 4,
		StartAttack = 5,
		Attack = 6,
		Finished = 7,
	}

	internal static SiegeController 下万丝丛业丁一丕丁; //Field offset: 0x0
	private const float 七丗与丄三万丟丄专; //Field offset: 0x0
	private const float 丄丗且三上丙下三丈; //Field offset: 0x0
	internal static float 丗世丛三丙丄三丑丄; //Field offset: 0x8
	internal static float 丏丛丌丝丏丙丆丏丆; //Field offset: 0xC
	public float timerWaitOtherClan; //Field offset: 0x20
	public float timerWaitClanMembers; //Field offset: 0x24
	[丂且丙丏且丂丟业丂]
	public 三下丕丐丙丅七下下 roomStatus; //Field offset: 0x28
	[丂且丙丏且丂丟业丂]
	public 三下丕丐丙丅七下下 lastRoomStatus; //Field offset: 0x2C
	public float matchTime; //Field offset: 0x30
	private float 丞丌丙丞丏丞丘三世; //Field offset: 0x34
	private float 丐与丄三三与丙丙专; //Field offset: 0x38
	private PhotonView 丞万下且丄与上且丙; //Field offset: 0x40
	[SerializeField]
	internal List<NetworkStartTable> team1; //Field offset: 0x48
	[SerializeField]
	internal List<NetworkStartTable> team2; //Field offset: 0x50
	internal List<NetworkStartTable> 丟三丒一丆业丗丈三; //Field offset: 0x58
	public List<丆与丘万丌丒丒丌丁> connectingTeam1; //Field offset: 0x60
	public List<丆与丘万丌丒丒丌丁> connectingTeam2; //Field offset: 0x68
	private List<丆与丘万丌丒丒丌丁> 丐丅丛七丏丈丟七且; //Field offset: 0x70
	public bool playerStarted; //Field offset: 0x78
	public bool matchStarted; //Field offset: 0x79
	public bool goInterfaceShowed; //Field offset: 0x7A
	[HideInInspector]
	public bool fortInit; //Field offset: 0x7B
	private float 丑不业东丈丗丙丙丐; //Field offset: 0x7C
	private float 三世丏东与且世七丌; //Field offset: 0x80
	private float 丙七丅七丄万丂丕丄; //Field offset: 0x84
	[HideInInspector]
	public int mySiegeTeam; //Field offset: 0x88
	public GameObject gatesPosition; //Field offset: 0x90
	private readonly int 丏三丈丘三丑丌丅丘; //Field offset: 0x98
	private readonly int 丞丈丒丄丗丂上且东; //Field offset: 0x9C
	private readonly int 世世丂丛万丙丏下丁; //Field offset: 0xA0
	private readonly int 丙丗专且且三与万丛; //Field offset: 0xA4
	private WorldPosIndicationItem 业与丟丛丛丄业丂万; //Field offset: 0xA8
	private WorldPosIndicationItem 东丂丈丈丗丑万丝不; //Field offset: 0xB0
	public SiegeTeamsController teamsController; //Field offset: 0xB8
	private bool 丙丌丐丕且丈世东丐; //Field offset: 0xC0
	[HideInInspector]
	public float team1Progress; //Field offset: 0xC4
	private float 丂丑丆万丄一丟丌业; //Field offset: 0xC8
	private bool 下丟丄丆丕七世丑专; //Field offset: 0xCC
	[HideInInspector]
	public float team2Progress; //Field offset: 0xD0
	private float 与丗丏七万丆丙丑丂; //Field offset: 0xD4
	private bool 丗万万丂上丞丝下丌; //Field offset: 0xD8
	private bool 丁丗与丝业丟丌丝三; //Field offset: 0xD9
	private bool 上丟三专上丟丕丆且; //Field offset: 0xDA
	public Dictionary<Int32, 与且丝丐丞万丅世丟> connectingPlayerCharacters; //Field offset: 0xE0
	public Dictionary<Int32, 与且丝丐丞万丅世丟> connectingPlayerCharactersBuffer; //Field offset: 0xE8
	public 万业丒丄丞且丒丄与 fort1Animation; //Field offset: 0xF0
	public 万业丒丄丞且丒丄与 fort2Animation; //Field offset: 0xF8
	[HideInInspector]
	public bool myFortReady; //Field offset: 0x100
	private List<SiegeCharacterPoint> 丒且丂丏丝丆丕丑丌; //Field offset: 0x108
	public string winnerText; //Field offset: 0x110
	private bool 三三丕丝且丝丂七且; //Field offset: 0x118

	private WorldPosIndicationItem 七丑丞万丆专丛万专
	{
		private get { } //Length: 149
	}

	public bool 七丕下丒丒东丈丕丆
	{
		 get { } //Length: 315
	}

	public bool 丄丒丘丏丗丂丒丏丗
	{
		 get { } //Length: 38
	}

	internal float 丅丁丂丘丌丁丒丌不
	{
		internal get { } //Length: 9
	}

	internal bool 三丗下丏丆下不丆世
	{
		internal get { } //Length: 8
	}

	private WorldPosIndicationItem 丌丄东丘一丅丅万东
	{
		private get { } //Length: 174
	}

	public float 丌丞丆专丒不丘丑丗
	{
		 get { } //Length: 6
	}

	internal float 与上丝丘丈丟七七万
	{
		internal get { } //Length: 9
	}

	public int 丏丌丞丐世丌丂上且
	{
		 get { } //Length: 60
	}

	public SiegeContainerGUI 丏丗不一丐下丅丅丟
	{
		 get { } //Length: 206
	}

	public bool 丑丑专万丗不丐丌丌
	{
		 get { } //Length: 67
	}

	public bool 世丄丌丐丂不丁丆丈
	{
		 get { } //Length: 64
	}

	public bool 丘万丒上丈丈专下丂
	{
		 get { } //Length: 8
	}

	private static int 丘且丒丄上丞丁丕专
	{
		private get { } //Length: 102
	}

	public 三下丕丐丙丅七下下 丝丌丛世丆丗专丟丂
	{
		 get { } //Length: 260
		 set { } //Length: 478
	}

	internal bool 丝且丗一丂丙上世丟
	{
		internal get { } //Length: 8
	}

	private static SiegeController() { }

	public SiegeController() { }

	public void AddRoundTime(float 与丒丘一丌不万万丘) { }

	private void Awake() { }

	public void CheackActualsForts() { }

	public bool CheckForEndRound() { }

	public void DestroyMyPlayer() { }

	public int get_attackTeam() { }

	public bool get_calculateRatingOnNullPlayer() { }

	public bool get_canPause() { }

	public SiegeContainerGUI get_containerUI() { }

	public bool get_inAttackTeam() { }

	public bool get_isMaster() { }

	public bool get_isRoundEnding() { }

	public 三下丕丐丙丅七下下 get_roomStatusGlobal() { }

	public float get_timeLeft() { }

	public string GetAnalyticsEndReasonLabel() { }

	public 与且丝丐丞万丅世丟 GetCharacterForConnectingPlayer(丆与丘万丌丒丒丌丁 丝丆丈丌丟丄丑下丌) { }

	public 与且丝丐丞万丅世丟 GetCharacterForConnectingPlayerNotCreate(丆与丘万丌丒丒丌丁 丝丆丈丌丟丄丑下丌) { }

	public int GetTeam1Distance() { }

	public int GetTeam2Distance() { }

	public string GetWinningLabel(int 丗上下与丈东不丑与) { }

	public int GetWinningTeam() { }

	private void LateUpdate() { }

	private void OnDestroy() { }

	private void OnDisable() { }

	public override bool OnEventFired(byte 丞丌七丄丝丈与且且, Object[] 丌丗与丈丂下丂丛七) { }

	private void OnPhotonPlayerConnected(丆与丘万丌丒丒丌丁 丝丆丈丌丟丄丑下丌) { }

	public void set_roomStatusGlobal(三下丕丐丙丅七下下 丞丟丟上七丗不下丐) { }

	public void ShowBrokenGateSiegeEvent(float 与丒丘一丌不万万丘) { }

	public void ShowFortHit() { }

	public void ShowSiegeEvent(string 三上上丒东丘丝一丅, bool 丘丐世上丌丗丐业丈) { }

	public void ShowSiegeStartEvent() { }

	public void ShowTimeEndSiegeEvent(int 丑丏丗丙丄丏丁不且) { }

	private void Update() { }

	internal float 丁一丅丂上丒三丗东() { }

	private void 丂丝丐丟东丘世丝上() { }

	private void 七丑丑且万三东丝丞(int 丌业丄丅丑丘丙三丛, String[] 丌且丛丁丘与专专下, String[] 三丆三与丈三三上丅) { }

	private void 七丒下丛丈丛丝丞丕() { }

	private void 七丘且不丒业与丝与() { }

	private void 丄不丌丂丅丕下万丆() { }

	private void 丄丏丒业丄丁东丌万(out WorldPosIndicationItem 丈丗丞一丐丆下丅世, Transform 下丑丞丛丛丏世丐丆) { }

	private void 丅丞丟世上丙上丕丂() { }

	private void 丆上丝丒丙丐世丌丐(int 七下世丂丟不东一丈) { }

	private void 丆丘丗丘下丂丅且丐() { }

	internal bool 丆丟丙与丏丂丒三业() { }

	private void 万丏上万丞丐丘不丞() { }

	private static int 三丞丝丛丞丄丌丈下() { }

	private void 上丟丒丐不丁一丙世() { }

	private void 下丂丟不丏丌丒下丝(float 上丅丌东丛丒上丆东, float 上专丒东万一丘丐丌, float 丂丑丆万丄一丟丌业, float 与丗丏七万丆丙丑丂, bool 下丟丄丆丕七世丑专, bool 丗万万丂上丞丝下丌, int 不丕丏与丂且丐丏丅) { }

	private void 下与七世不万丙丁丄() { }

	internal void 下专丕丑七东七七丏(float 且丆万一且东丘丒一) { }

	private bool 丌不一业丏丄丏一丌() { }

	private void 不丏丝丅丂七丙丌丐(三下丕丐丙丅七下下 丁丁世丛专且丈与丙) { }

	internal bool 不丒东一不丑业丌丄() { }

	private void 不丗东丝东上丛上丝() { }

	private void 不世业丑万与丝丐丁(bool 且丞丘丕丂专丙丝丝 = false) { }

	private void 与下一丆下万与丘丌(float 上丅丌东丛丒上丆东, float 上专丒东万一丘丐丌, float 丂丑丆万丄一丟丌业, float 与丗丏七万丆丙丑丂, bool 下丟丄丆丕七世丑专, bool 丗万万丂上丞丝下丌) { }

	private void 与丕丏世丕丒丏丌丅(万业丒丄丞且丒丄与 丒三下万丌丈不丈丆, SiegeCharacterPoint[] 丕丘丑三丄上一丑东, int 丌业丄丅丑丘丙三丛) { }

	private int 与丕丛一且且东丈丟(int 丌业丄丅丑丘丙三丛) { }

	internal void 丏丏丗业东七东丛万(float 丞业七万一丞丂上丝) { }

	private void 丒专下丂丛丅丞丕东(float 丞业七万一丞丂上丝) { }

	private WorldPosIndicationItem 专专且丁三丒东丂丐() { }

	private void 且丗丁专丘三丕丐丘(int 丗上下与丈东不丑与) { }

	private void 丕丆一下丑丗一丗丕(SiegeCharacterPoint[] 丕丘丑三丄上一丑东, int 丌业丄丅丑丘丙三丛) { }

	private void 世丟不世丅丂三丏业(float 丞丛丁丂丙丄丅丈丑, int 丐丂专丞丅丘东丑丑) { }

	private int 丘丄丌丁丐丕丈不不(string 丆万万丄丒丂三万丈, int 丝丑丞下丅世丞丛不) { }

	private void 丘丑世三与丂不丗丟() { }

	private void 丙万丆三与丒七丘业(int 丌业丄丅丑丘丙三丛) { }

	private string 业丌丘丒东且万丗丌() { }

	private bool 业丘丒且丗专东丛丝() { }

	internal float 东丄丁丆丝丑丄丙与() { }

	private WorldPosIndicationItem 东丟丞丛丝与不专一() { }

	private void 丝丞七万丆丙丛三丅(bool 下丙丑业丂与丕丕丟) { }

	private void 丟丐丘丝丘丘下专丈(int 丗上下与丈东不丑与) { }

}
