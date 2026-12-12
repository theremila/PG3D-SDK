//Type is in global namespace

internal sealed class SiegeController : MonoBehaviour, 丌三业丗丞与丕下丅
{
	internal class 与且丙丏丅丞丝业丒
	{
		private float 业丄丐丙丁与不丌一; //Field offset: 0x10
		public int 七三世丑东丗丞三丐; //Field offset: 0x14
		public bool 丘且丆丆丒且三丕丟; //Field offset: 0x18
		public bool 丛丄与丅丝专且丄一; //Field offset: 0x19
		public float 上一上丞丌丗专丗丁; //Field offset: 0x1C
		public float 丒下丐丅不丌上一三; //Field offset: 0x20
		public String[] 丆丁丙丈下丁一丛三; //Field offset: 0x28
		public string 下丗与丄万丑世业与; //Field offset: 0x30
		public Texture 丛丒丏万专丑丞世丏; //Field offset: 0x38

		public 与且丙丏丅丞丝业丒(String[] 丆丁丙丈下丁一丛三) { }

		internal bool 三丐丕丐丑丆万丗丗(NetworkStartTable 丅丙丅丑上丂东丑丝) { }

		public void 丝丘专丗且三丄东丗() { }

		internal void 丞下丂丈万丅丁丈专(NetworkStartTable 丅丙丅丑上丂东丑丝) { }

	}

	internal enum 且丒丁且三丗三上专 : int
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

	internal static SiegeController 上业三三专丝世业世; //Field offset: 0x0
	private const float 与业丙丆丕丕万与丛; //Field offset: 0x0
	private const float 丟下丐一丁不丕丝与; //Field offset: 0x0
	internal static float 丝丆丕一且业丏下丞; //Field offset: 0x8
	internal static float 丂丘丅三业丝丈丈且; //Field offset: 0xC
	public float timerWaitOtherClan; //Field offset: 0x20
	public float timerWaitClanMembers; //Field offset: 0x24
	[丆丁丟三七世业业丝]
	public 且丒丁且三丗三上专 roomStatus; //Field offset: 0x28
	[丆丁丟三七世业业丝]
	public 且丒丁且三丗三上专 lastRoomStatus; //Field offset: 0x2C
	public float matchTime; //Field offset: 0x30
	private float 丂东世丕且一丞丁丈; //Field offset: 0x34
	private float 丁丌七丆丏丕七丌丙; //Field offset: 0x38
	private PhotonView 世丄与丛丌丑且世业; //Field offset: 0x40
	[SerializeField]
	internal List<NetworkStartTable> team1; //Field offset: 0x48
	[SerializeField]
	internal List<NetworkStartTable> team2; //Field offset: 0x50
	internal List<NetworkStartTable> 丞丟丘丏丈七丂且丒; //Field offset: 0x58
	public List<丐下丏丘三丙上三三> connectingTeam1; //Field offset: 0x60
	public List<丐下丏丘三丙上三三> connectingTeam2; //Field offset: 0x68
	private List<丐下丏丘三丙上三三> 下上不丈丐丄丅丅丌; //Field offset: 0x70
	public bool playerStarted; //Field offset: 0x78
	public bool matchStarted; //Field offset: 0x79
	public bool goInterfaceShowed; //Field offset: 0x7A
	[HideInInspector]
	public bool fortInit; //Field offset: 0x7B
	private float 与丑丈丐一丝丗丘丘; //Field offset: 0x7C
	private float 丝世不下丛丕丁丂丏; //Field offset: 0x80
	private float 万丟丂丌丕东丈七东; //Field offset: 0x84
	[HideInInspector]
	public int mySiegeTeam; //Field offset: 0x88
	public GameObject gatesPosition; //Field offset: 0x90
	private readonly int 七丛丌丏专一业丞丑; //Field offset: 0x98
	private readonly int 东丏丑且专丛丁三丁; //Field offset: 0x9C
	private readonly int 丛下世丁丞不丗丏丁; //Field offset: 0xA0
	private readonly int 丁七丄上业丟丛上丌; //Field offset: 0xA4
	private WorldPosIndicationItem 一丒且七丐丞丒丘丏; //Field offset: 0xA8
	private WorldPosIndicationItem 丕七上丟与丟丁七丂; //Field offset: 0xB0
	public SiegeTeamsController teamsController; //Field offset: 0xB8
	private bool 丕丈丙三下丗万东一; //Field offset: 0xC0
	[HideInInspector]
	public float team1Progress; //Field offset: 0xC4
	private float 丗业丅与丒丘三东且; //Field offset: 0xC8
	private bool 不丑下丅业七丒丛万; //Field offset: 0xCC
	[HideInInspector]
	public float team2Progress; //Field offset: 0xD0
	private float 丘专世丞丅且丝丘一; //Field offset: 0xD4
	private bool 丗丁丏丁上丟丛且下; //Field offset: 0xD8
	private bool 丂七业丈丞上丆与丂; //Field offset: 0xD9
	private bool 丁丈下丑丒且丕业且; //Field offset: 0xDA
	public Dictionary<Int32, 万丂丞丝丑丕丐丘丅> connectingPlayerCharacters; //Field offset: 0xE0
	public Dictionary<Int32, 万丂丞丝丑丕丐丘丅> connectingPlayerCharactersBuffer; //Field offset: 0xE8
	public 与且丙丏丅丞丝业丒 fort1Animation; //Field offset: 0xF0
	public 与且丙丏丅丞丝业丒 fort2Animation; //Field offset: 0xF8
	[HideInInspector]
	public bool myFortReady; //Field offset: 0x100
	private List<SiegeCharacterPoint> 业且丒一上上丙一世; //Field offset: 0x108
	public string winnerText; //Field offset: 0x110
	private bool 一业丆与丁万丙丈丞; //Field offset: 0x118

	public float 丁上丙丌不业丆丒丗
	{
		 get { } //Length: 6
	}

	public bool 七丞丌丈不与丆丑丐
	{
		 get { } //Length: 315
	}

	public bool 丆一丈东丟丛丘丘丆
	{
		 get { } //Length: 64
	}

	internal bool 丆与丘丁丌丄东不专
	{
		internal get { } //Length: 8
	}

	public bool 上丈一不丞丅丟万丝
	{
		 get { } //Length: 8
	}

	public bool 丌丁且丕业专三丟且
	{
		 get { } //Length: 67
	}

	private static int 不三三丄丁与且丙丅
	{
		private get { } //Length: 102
	}

	internal bool 不丏专丛丝丝丆丄与
	{
		internal get { } //Length: 8
	}

	public bool 与丒七东业丘丙世丑
	{
		 get { } //Length: 38
	}

	private WorldPosIndicationItem 丐丑丌丑丏丝丂丁七
	{
		private get { } //Length: 174
	}

	public 且丒丁且三丗三上专 专世丅一不丘上丏世
	{
		 get { } //Length: 260
		 set { } //Length: 478
	}

	public int 丗东丒丁丗丂一丈丈
	{
		 get { } //Length: 60
	}

	internal float 丕七与下东专上丂丘
	{
		internal get { } //Length: 9
	}

	private WorldPosIndicationItem 业丅丞七丒丒七一且
	{
		private get { } //Length: 149
	}

	public SiegeContainerGUI 丝上丘丟三丝丆不丆
	{
		 get { } //Length: 206
	}

	internal float 丞丏与丁丌丁下丅且
	{
		internal get { } //Length: 9
	}

	private static SiegeController() { }

	public SiegeController() { }

	public void AddRoundTime(float 丏一丒上丛丝丏三丌) { }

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

	public 且丒丁且三丗三上专 get_roomStatusGlobal() { }

	public float get_timeLeft() { }

	public string GetAnalyticsEndReasonLabel() { }

	public 万丂丞丝丑丕丐丘丅 GetCharacterForConnectingPlayer(丐下丏丘三丙上三三 一丐丈世丐世丙丙一) { }

	public 万丂丞丝丑丕丐丘丅 GetCharacterForConnectingPlayerNotCreate(丐下丏丘三丙上三三 一丐丈世丐世丙丙一) { }

	public int GetTeam1Distance() { }

	public int GetTeam2Distance() { }

	public string GetWinningLabel(int 丆丕三丙万万丄丝专) { }

	public int GetWinningTeam() { }

	private void LateUpdate() { }

	private void OnDestroy() { }

	private void OnDisable() { }

	public override bool OnEventFired(byte 丌世七业丅丏丞丄丘, Object[] 丐丂丑丁且上一三丟) { }

	private void OnPhotonPlayerConnected(丐下丏丘三丙上三三 一丐丈世丐世丙丙一) { }

	public void set_roomStatusGlobal(且丒丁且三丗三上专 丞丟丙丅下万丒丙七) { }

	public void ShowBrokenGateSiegeEvent(float 丏一丒上丛丝丏三丌) { }

	public void ShowFortHit() { }

	public void ShowSiegeEvent(string 丘业丑丕丕丅丙与不, bool 丐丒丙丝丕丄东丝丑) { }

	public void ShowSiegeStartEvent() { }

	public void ShowTimeEndSiegeEvent(int 丅不七丛丁丒丗丄丅) { }

	private void Update() { }

	private bool 丂丄丙丆丕丑丄丞丄() { }

	private void 七丏七丁丏七丘东丛() { }

	internal bool 七丛下上丘三与丈丗() { }

	private int 丄丈丒丐与丒丕世与(int 上三丐一丙丙上丞丙) { }

	private void 丄下丘业且业丈丈丒() { }

	private WorldPosIndicationItem 丄丑丒丂丈业丟丛丄() { }

	internal float 丄丘丙万丅丟专世下() { }

	private void 丅丂丘七万不丙丙丁(int 上三丐一丙丙上丞丙) { }

	private void 丅三丙丈且七丐下丅(float 丕丐丛下丟丁丗丛七, int 丞下丕世丏三丕丘丅) { }

	private WorldPosIndicationItem 丅不丝丒丄丒丅丕下() { }

	private static int 丅丑丌丟三丘丞丞丌() { }

	internal void 丅专丑丒上一三丏丄(float 业丏丝不业丆上丌丝) { }

	private void 丆丄丙丞丛与丛丕且(int 丆丕三丙万万丄丝专) { }

	private void 丆世不丝上丞世丄业() { }

	private void 万丁丝丈丛丟丑丏东(int 丆丕三丙万万丄丝专) { }

	private void 丈且丟上下丅丑丕丕() { }

	private int 三丐不丄丅丏丟丌万(string 丏丆世上万丙丁一专, int 丐丑丛丙丛万丁丑不) { }

	private void 三丑丆丝丒丕丅专丙() { }

	private string 三世丙丞丐七丕丕万() { }

	private void 下丗丕七七丛下丘丏() { }

	private void 不丂三丁东丘丆丛三() { }

	private void 与丅且丑丑丅丙一且(int 上三丐一丙丙上丞丙, String[] 且丕丕一丟专丒丟丌, String[] 丛万丈上丝世丐丗不) { }

	private void 丏丄丛与丌丒丒丑一(bool 业三丈丆丘丆丕专丑) { }

	private void 丑丆丘且与丒丗丕丕(SiegeCharacterPoint[] 丕丂丄丐丙三万丕丙, int 上三丐一丙丙上丞丙) { }

	private bool 丒七下丈丆丑丌丒丌() { }

	private void 丒丒丙丑七丟丈丈与(out WorldPosIndicationItem 丐丘与上七丐丄且丑, Transform 上世业且丁丝且丆丘) { }

	internal void 专三丒丛丞丗不丅丏(float 丞万下上丒七丅丒丒) { }

	private void 丗不下丙且丄一不丏() { }

	private void 丕丁业专丕丄丝与上(float 业丏丝不业丆上丌丝) { }

	private void 世丈世且丗一丅与一(float 丁丝且业业丄丞丝丈, float 丆世与上丘丏专上世, float 丗业丅与丒丘三东且, float 丘专世丞丅且丝丘一, bool 不丑下丅业七丒丛万, bool 丗丁丏丁上丟丛且下) { }

	private void 世三三丗三丌丘且丕(bool 丌不丐丆东丛丆世丑 = false) { }

	private void 世与丆丑丐丑专与丏() { }

	private void 丘丆丙丑丌丐专丑丈() { }

	private void 业丄丐专一下一丕丂(与且丙丏丅丞丝业丒 专丂丁丞丙世丘丈三, SiegeCharacterPoint[] 丕丂丄丐丙三万丕丙, int 上三丐一丙丙上丞丙) { }

	private void 业丒丆下丑万七业下(float 丁丝且业业丄丞丝丈, float 丆世与上丘丏专上世, float 丗业丅与丒丘三东且, float 丘专世丞丅且丝丘一, bool 不丑下丅业七丒丛万, bool 丗丁丏丁上丟丛且下, int 丙丅业三下丈丕东三) { }

	internal float 丛丈且丅东丑与丐东() { }

	private void 东丗七且丗丙丅东丂(且丒丁且三丗三上专 上丌丗不丏业丙且丂) { }

	internal bool 东丞丅三丞丞七丗丂() { }

	private void 丟丁丄丘丄丘上世丏() { }

	private void 丟丄万不丕丅丄丙丝(int 丄丐丏专下丗丅丄丁) { }

}
