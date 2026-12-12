//Type is in global namespace

internal sealed class PlantTheBombController : VTableHolder, 丌三业丗丞与丕下丅
{
	[CompilerGenerated]
	private sealed class 丁丙专丆丁丝与丅专 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public PlantTheBombController <>4__this; //Field offset: 0x20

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
		public 丁丙专丆丁丝与丅专(int <>1__state) { }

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

	internal enum 丆丏丑丟丄丆丝丑丗 : int
	{
		Waiting = 0,
		InRound = 1,
		NotInRound = 2,
		ChangingSides = 3,
		End = 4,
		None = 5,
	}

	private enum 万丝丗七三丆不业业 : byte
	{
		notActivated = 0,
		activated = 1,
		defused = 2,
		exploded = 3,
	}

	private enum 丕丒丐丁丁丙丑世东 : int
	{
		none = 0,
		plantingMyCommand = 1,
		plantingEnemyCommand = 2,
		defusing = 3,
	}

	internal enum 丟丕丛东丈丆丘不丏 : int
	{
		None = 0,
		KillWin = 1,
		BombExplodeWin = 2,
		TimedOutWin = 3,
		TimedOutDraw = 4,
		BombDefuseWin = 5,
	}

	internal static PlantTheBombController 丑一三丏不丞上丅万; //Field offset: 0x0
	[CompilerGenerated]
	private static Action<Int32, Int32> 丅七丈丐与丝丌下丂; //Field offset: 0x8
	private string 丟丞丘丌丛丌上丌丝; //Field offset: 0x30
	internal double 丝东丐东与专七万丈; //Field offset: 0x38
	internal int 丁下业三上且万丂丌; //Field offset: 0x40
	internal bool 丒东上丂丗不东世丗; //Field offset: 0x44
	internal bool 丁丛下丅丘东世业专; //Field offset: 0x45
	private double 丞丂万上不上万丗丘; //Field offset: 0x48
	private double 三丑且不丌上丑丆丆; //Field offset: 0x50
	private double 三丛丆万丅丐一丏丛; //Field offset: 0x58
	private double 丂七上丂东丑业丌一; //Field offset: 0x60
	private double 且丛丟上丛且丑丆丛; //Field offset: 0x68
	internal double 丅丁丕三丌丗丟丗业; //Field offset: 0x70
	internal double 丅丟东丘丞丟上丄丈; //Field offset: 0x78
	private bool 丒一上与丏丏且丆丂; //Field offset: 0x80
	private 丕丒丐丁丁丙丑世东 丙丕丒丕丑东丏丛丕; //Field offset: 0x84
	private 万丝丗七三丆不业业 不不丏丘丁上丈万下; //Field offset: 0x88
	private byte 七不丑丝丈一东三丛; //Field offset: 0x89
	[SerializeField]
	private PlantingZone zoneA; //Field offset: 0x90
	[SerializeField]
	private PlantingZone zoneB; //Field offset: 0x98
	[SerializeField]
	private PlantedBomb plantedBomb; //Field offset: 0xA0
	private bool 三丈东与丟不丝丝业; //Field offset: 0xA8
	private double 世丟业丁下丄世下东; //Field offset: 0xB0
	private double 丟业不三东丙上与丕; //Field offset: 0xB8
	private double 丈业上世丁丅东丙三; //Field offset: 0xC0
	private bool 与丐丒丅丛丘丞上丅; //Field offset: 0xC8
	private bool 丝丗一下丏丗丕一丕; //Field offset: 0xC9
	private 丆丏丑丟丄丆丝丑丗 丑丝丒丌丘下丏万一; //Field offset: 0xCC
	private double 丗丁且丞丅业上下且; //Field offset: 0xD0
	private double 且七丞东丐丑世且专; //Field offset: 0xD8
	private double 丑下且七丑三丕三东; //Field offset: 0xE0
	private double 不丐与不丏一丆丕丆; //Field offset: 0xE8

	internal static event Action<Int32, Int32> 丅七丈丐与丝丌下丂
	{
		[CompilerGenerated]
		internal add { } //Length: 261
		[CompilerGenerated]
		internal remove { } //Length: 261
	}

	internal 丆丏丑丟丄丆丝丑丗 一世丂丟丙与丅丆东
	{
		internal get { } //Length: 401
		internal set { } //Length: 259
	}

	public double 丁上丙丌不业丆丒丗
	{
		 get { } //Length: 127
	}

	public double 丁丑一丁丅丝与丞丝
	{
		 get { } //Length: 110
	}

	public bool 丂七丗专丏七丈丌丙
	{
		 get { } //Length: 1181
	}

	internal bool 丂万丆丟东丌丐丅丛
	{
		internal get { } //Length: 388
	}

	public float 丂丙与专东万丙丕丝
	{
		 get { } //Length: 64
	}

	public static bool 丄与丞不丌丑业丅丐
	{
		 get { } //Length: 261
	}

	internal bool 丄丛与丈丝丐丕业七
	{
		internal get { } //Length: 340
	}

	public static int 丆业丗丑丛世丅七丁
	{
		 get { } //Length: 477
	}

	internal double 万丛丗业丞且丗丕丁
	{
		internal get { } //Length: 379
		internal set { } //Length: 262
	}

	internal int 丈且丌且丟丁下丐丅
	{
		internal get { } //Length: 389
		internal set { } //Length: 259
	}

	public bool 三七丛丒丗丟一丆丙
	{
		 get { } //Length: 46
	}

	public bool 三东业一丌丙丗丁丂
	{
		 get { } //Length: 862
	}

	public bool 上丂丏丘丞丌七丘七
	{
		 get { } //Length: 11
	}

	public bool 下丁七丒丒丟世一七
	{
		 get { } //Length: 405
	}

	internal static bool 下与丅世丙世七与丙
	{
		internal get { } //Length: 616
	}

	private bool 不一丈丁一丗下丙丝
	{
		private get { } //Length: 69
	}

	public bool 丏丒东丁丛丕且丏丆
	{
		 get { } //Length: 870
	}

	public static bool 丐丛丈万丙丅七丏丝
	{
		 get { } //Length: 650
	}

	internal double 丐丞东丂一且不丑下
	{
		internal get { } //Length: 379
		internal set { } //Length: 262
	}

	public static bool 丑上下丘丑丌丌丗丈
	{
		 get { } //Length: 621
	}

	private bool 丒丏丑丘丕丝业丑丕
	{
		private get { } //Length: 373
	}

	public Player_move_c 专且丘丘三业上上丁
	{
		 get { } //Length: 426
	}

	private int 专丘丛且与且丕上丑
	{
		private get { } //Length: 219
	}

	public bool 丗下丙丌专七丁丝丌
	{
		 get { } //Length: 120
	}

	internal int 且三丄丞丘下丐专东
	{
		internal get { } //Length: 378
		internal set { } //Length: 259
	}

	internal float 丕且世万丞丁万世丟
	{
		internal get { } //Length: 10
	}

	internal int 世丈且丌丄丈七丘丌
	{
		internal get { } //Length: 389
		internal set { } //Length: 259
	}

	internal int 丘丏丁丕且丁丁丘丐
	{
		internal get { } //Length: 392
		internal set { } //Length: 259
	}

	public bool 业丏丆丝业丏丑丄丝
	{
		 get { } //Length: 46
	}

	public bool 东一丟一上丐下丂不
	{
		 get { } //Length: 136
	}

	internal float 东丆丘丞业丁丐业丁
	{
		internal get { } //Length: 10
	}

	internal int 东丗上丅专丆丗丆丞
	{
		internal get { } //Length: 378
		internal set { } //Length: 259
	}

	public static int 丝丅业专世丈丘上丐
	{
		 get { } //Length: 477
	}

	public bool 丞丈丂丞丗万与丝丑
	{
		 get { } //Length: 1190
	}

	internal 丟丕丛东丈丆丘不丏 丟且丝丈丙上丌丈丗
	{
		internal get { } //Length: 401
		internal set { } //Length: 259
	}

	private static PlantTheBombController() { }

	public PlantTheBombController() { }

	private void Awake() { }

	public void FillAllValues() { }

	public static bool get_BlockControls() { }

	public static bool get_BlockScoreAndKillStreak() { }

	public Player_move_c get_BombActorPlayerMoveC() { }

	public double get_goTimer() { }

	public bool get_IsBombDefused() { }

	public bool get_isEnemyTeamBomberRole() { }

	public bool get_isEnemyTeamWithBombIcon() { }

	public bool get_isEnemyTeamWithCuttersIcon() { }

	public bool get_isGo() { }

	public bool get_isInRound() { }

	public bool get_isMyTeamBomberRole() { }

	public bool get_isMyTeamWithBombIcon() { }

	public bool get_isMyTeamWithCuttersIcon() { }

	public bool get_isShowGo() { }

	public float get_myRespawnCooldown() { }

	public static bool get_ReduceSensitiviity() { }

	public static int get_teamOnePlayersAlive() { }

	public static int get_teamTwoPlayersAlive() { }

	public double get_timeLeft() { }

	private void OnDestroy() { }

	private void OnDisconnectedFromPhoton() { }

	public override bool OnEventFired(byte 东三丑丗丟丟丑丘与, Object[] 丐丂丑丁且上一三丟) { }

	private void OnPhotonPlayerConnected(丐下丏丘三丙上三三 一丐丈世丐世丙丙一) { }

	public int SelectBomberCommand(int 丘七丕且世七丕专丛) { }

	[IteratorStateMachine(typeof(丁丙专丆丁丝与丅专))]
	private IEnumerator Start() { }

	private void Update() { }

	private void 一丐丈丄上丄丟丛七() { }

	private void 一丝万万丕丐丏丑丌(bool 丌丆七丄丏万丆丗世 = false) { }

	private bool 一丟丅丙一丒万丗丌() { }

	private bool 丁一下丅丏丅丁丂与() { }

	private void 丁万丗一不丆丈丝与() { }

	internal double 丁下世丒专丏丄丏丌() { }

	private PlantingZone 丁丕丘万丘丂丌丟丒(int 东三丑丗丟丟丑丘与) { }

	private void 丂一丏丞丁专丆专下() { }

	private void 丂丁丙丘丗丂下上丕(丟丕丛东丈丆丘不丏 七丑丛与丄下七丅且, int 丆丕三丙万万丄丝专) { }

	private void 丂丂七丈丄且丟丞上() { }

	internal void 丂丅丅丁东丝丙丗丌(int 丞丟丙丅下万丒丙七) { }

	private PlantingZone 丂万三丏丌丟世丆与() { }

	private void 丂业不业丛业七丑丈(int 丒一丘丑世且丕丞丒, int 丙丁丆专丘丆与丌上) { }

	internal float 七专丙万丈一与丘丂() { }

	internal int 七丘丟七丞丘丘专丐() { }

	internal float 丄丂丝丝丁丈丂东丕() { }

	private void 丅丑丟业专丂业丞七(int 丒一丘丑世且丕丞丒, int 丙丁丆专丘丆与丌上) { }

	internal void 丅丕丙上丒丌丆世一(int 丞丟丙丅下万丒丙七) { }

	private void 丅丝丄丞丘丐上业丈() { }

	private void 万丆不上不丅专上一() { }

	private void 万丒七丘丕下丝丌丝() { }

	private void 三万丌丄丅丑不业丄() { }

	internal float 三丐与世世且万下东(float 丘丝丄丞丝丛丟丆丘, bool 丗丝丑丂且丆丌七丟 = false) { }

	private void 三专丛丐业上丘七丝() { }

	internal void 三丗丟丁丕与丑丄丝(int 丞丟丙丅下万丒丙七) { }

	internal void 上丂一三丏丕与丒丛(Player_move_c 一丐丈世丐世丙丙一) { }

	private void 上上一丘东三七东下() { }

	internal void 下万丗丁七且丌丆三(double 丞丟丙丅下万丒丙七) { }

	private void 下下丞三丐丑上万七() { }

	private void 下丏一不丏丄丈业一() { }

	private void 下专丂丞不万丆丗下() { }

	private void 丌丂丈丈丑丁丘丞丛() { }

	internal 丟丕丛东丈丆丘不丏 丌丄丞丆与丂三不丅() { }

	private void 丌三丅下丄丕专丌且() { }

	internal void 丌上业丆丕丙丙三下(丆丏丑丟丄丆丝丑丗 丞丟丙丅下万丒丙七) { }

	internal void 丌丏丂七一丛丕丈世(丟丕丛东丈丆丘不丏 丞丟丙丅下万丒丙七) { }

	internal static bool 丌丗丕丗丈丒丆与上() { }

	private void 丌世专丐丗世丐丒丁() { }

	[CompilerGenerated]
	internal static void 不丌丟丆丑丄专世丑(Action<Int32, Int32> 丞丟丙丅下万丒丙七) { }

	internal void 不不丕丑丛丞专丕丄(double 丞丟丙丅下万丒丙七) { }

	private int 不丐万丌丁一丞下丘() { }

	internal int 不丗丝且丝万与丒丒() { }

	private void 不丙丂丏丝丑丐下三() { }

	private void 与丁丏万一专丞丈丆(丆丏丑丟丄丆丝丑丗 上丈丂丒丒丆丑丝东) { }

	private void 与七丒丗丑且与丗东() { }

	private void 与东丌丘丛上丘丙丆() { }

	private void 与丞丑丌世业丛不丛() { }

	private void 丏七丆丛下东不万丂() { }

	internal void 丐且丕下丟不丈丙丆() { }

	private void 丑丁丗丟三丅与丐丘() { }

	internal 丆丏丑丟丄丆丝丑丗 丑丞且与丒与丏世三() { }

	internal void 丒丁丑业东丄世丛下() { }

	private void 丒七下丁丛万丐丑丅(Hashtable 专丌世世一丝丙丁丂) { }

	private void 丒下丆丈丆三丒丑业() { }

	internal int 丒丐下丄丆东丒丑丒() { }

	internal void 丒丗丄丘丝丌丆丐丗() { }

	private void 丒且上丒东业丆丛丒() { }

	private void 专一丙上丕业丁三丌(int 丙丁丆专丘丆与丌上) { }

	internal double 专丛丏丛东丆丕丁丛() { }

	internal bool 丗且丐七丁丛丑世丂() { }

	private void 丗业丈丟丌丌东东丙() { }

	private void 丗丝丕丈丝丆一丟万(丕丒丐丁丁丙丑世东 万丟七丟丙丁丅丌丄) { }

	internal void 且丒丞世上丏东万丐() { }

	private void 丕不一且丘丂不丌丟() { }

	private void 世三三丗三丌丘且丕(丟丕丛东丈丆丘不丏 丐丛丐丂丛丅丞丕丂, int 丆丕三丙万万丄丝专) { }

	private void 世丌丒三丈丐专丘且() { }

	private int 世丝丞三丙丂下与东() { }

	internal void 世丟丗丐丙丂丗丆丏() { }

	private void 丘丆七上丈丁丗专东() { }

	internal void 丘专世东丄丄丐七与() { }

	internal int 丘且丑且丁丈丞丁丟() { }

	internal PlantingZone 丙上丝万丂丞七丕不() { }

	private void 丙丌丞七丕丗丈丏且() { }

	private void 丙且丞丗丑专丑不丅() { }

	private void 丙丝丑丈丈且上三与() { }

	private void 丙丞上丂丆丄丏丐丛() { }

	private void 丙丞业丐七一丟丌丂() { }

	internal void 业丗不丙且丆三且七(int 丞丟丙丅下万丒丙七) { }

	internal void 业丛丐丛丄万且丑丄() { }

	internal int 丛丂丕东东世丒世三() { }

	private void 东一丝丕上七丞丞万() { }

	private void 东不专万丕丛丏业丛() { }

	internal void 东丑丆丌丌丁东丗丗(PlantingZone 丈业东丞丑且一丆丗) { }

	internal void 东东世三丁丐丐世专() { }

	internal bool 丝丏世七且且丛丕丘() { }

	private void 丝且一专不下世业且() { }

	private void 丞丅丏七丑丌下丑一(int 不丑世丅丝丐丏丘丂) { }

	private void 丞不丗上上丒丐丟丕(int 丙丁丆专丘丆与丌上) { }

	private void 丟丅丁丕丘丙三丘丘(int 丙丁丆专丘丆与丌上) { }

	internal void 丟不丁丌丄不丂万丄(int 丞丟丙丅下万丒丙七) { }

	private void 丟东一一丝与丁丂丑() { }

	[CompilerGenerated]
	internal static void 丟丟丆丌七丈且丌一(Action<Int32, Int32> 丞丟丙丅下万丒丙七) { }

}
