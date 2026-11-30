//Type is in global namespace

internal sealed class PlantTheBombController : VTableHolder, 三上丏丆东丙下丂丐
{
	[CompilerGenerated]
	private sealed class 丁丛丈丝丘七丟万丟 : IEnumerator<Object>, IEnumerator, IDisposable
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
		public 丁丛丈丝丘七丟万丟(int <>1__state) { }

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

	private enum 三丙丛三丄丐上丄丁 : int
	{
		none = 0,
		plantingMyCommand = 1,
		plantingEnemyCommand = 2,
		defusing = 3,
	}

	internal enum 丕丌丈下专丏丟丈上 : int
	{
		Waiting = 0,
		InRound = 1,
		NotInRound = 2,
		ChangingSides = 3,
		End = 4,
		None = 5,
	}

	internal enum 丛丒丑丞丐丗下丑丒 : int
	{
		None = 0,
		KillWin = 1,
		BombExplodeWin = 2,
		TimedOutWin = 3,
		TimedOutDraw = 4,
		BombDefuseWin = 5,
	}

	private enum 丞世丟世丁专专丟丟 : byte
	{
		notActivated = 0,
		activated = 1,
		defused = 2,
		exploded = 3,
	}

	internal static PlantTheBombController 丒丘丆丒丟丕万东东; //Field offset: 0x0
	[CompilerGenerated]
	private static Action<Int32, Int32> 业丌不丁丑丞丄丘专; //Field offset: 0x8
	private string 丈丄丘丁世不丒丝丄; //Field offset: 0x30
	internal double 丞三丂丂专丟丙丐丆; //Field offset: 0x38
	internal int 不丌不丑东丈丈丛丘; //Field offset: 0x40
	internal bool 丟丂不丌东丏不三丗; //Field offset: 0x44
	internal bool 丞丒万东下不与与丅; //Field offset: 0x45
	private double 丗丘丐丙且丂上丁丂; //Field offset: 0x48
	private double 丕东业且丙丄丞世丆; //Field offset: 0x50
	private double 丆丑丐丏丘世丑上下; //Field offset: 0x58
	private double 与丒专七丄上业专东; //Field offset: 0x60
	private double 上七丌七丅不丘丑丛; //Field offset: 0x68
	internal double 丟丙东丑丗丁丙丁丙; //Field offset: 0x70
	internal double 丏丟丈且丄丙万丁丝; //Field offset: 0x78
	private bool 与丄丁三丐丛丄业丅; //Field offset: 0x80
	private 三丙丛三丄丐上丄丁 丟丁丝且丝业丐丞丛; //Field offset: 0x84
	private 丞世丟世丁专专丟丟 丁业丝丕丐丏丁丅万; //Field offset: 0x88
	private byte 七万上丟丈一丈丟与; //Field offset: 0x89
	[SerializeField]
	private PlantingZone zoneA; //Field offset: 0x90
	[SerializeField]
	private PlantingZone zoneB; //Field offset: 0x98
	[SerializeField]
	private PlantedBomb plantedBomb; //Field offset: 0xA0
	private bool 万丅业丆与三丆上丝; //Field offset: 0xA8
	private double 三丅万东丞丙丆与不; //Field offset: 0xB0
	private double 万丞上丁丄七且三丌; //Field offset: 0xB8
	private double 丝丘且丂丑丌丌丝丈; //Field offset: 0xC0
	private bool 丛丒上丅业上丆丄三; //Field offset: 0xC8
	private bool 一丞丝七丈世下丟丟; //Field offset: 0xC9
	private 丕丌丈下专丏丟丈上 世丆世东丅七丅且世; //Field offset: 0xCC
	private double 丘世丝丄丘丞丕七专; //Field offset: 0xD0
	private double 丒丞丁且丂下丅丑不; //Field offset: 0xD8
	private double 丐丌丙丟丁丝与丅专; //Field offset: 0xE0
	private double 丐丐东业与丂业丞世; //Field offset: 0xE8

	internal static event Action<Int32, Int32> 业丌不丁丑丞丄丘专
	{
		[CompilerGenerated]
		internal add { } //Length: 261
		[CompilerGenerated]
		internal remove { } //Length: 261
	}

	private int 一丄丙一丞上丝丂丂
	{
		private get { } //Length: 219
	}

	public bool 一丕丕上万下丗丑且
	{
		 get { } //Length: 405
	}

	public bool 丁丕业丙七丟上丂丑
	{
		 get { } //Length: 46
	}

	internal bool 丂丂业上七丆不丒万
	{
		internal get { } //Length: 340
	}

	internal int 七丐丘东丘丏专上丒
	{
		internal get { } //Length: 389
		internal set { } //Length: 259
	}

	internal 丕丌丈下专丏丟丈上 丄丆专丒上上下丌三
	{
		internal get { } //Length: 401
		internal set { } //Length: 259
	}

	public static int 丅丛丂丆丆丙丆世且
	{
		 get { } //Length: 477
	}

	private bool 丅丛不丅丁世上下一
	{
		private get { } //Length: 69
	}

	internal float 丆丁一丞上丏丕丞丞
	{
		internal get { } //Length: 10
	}

	internal double 丆丅丞世丛丕不丐专
	{
		internal get { } //Length: 379
		internal set { } //Length: 262
	}

	internal int 丆丛丅三世万丁丑世
	{
		internal get { } //Length: 378
		internal set { } //Length: 259
	}

	public Player_move_c 丈丒不不东丗丄不专
	{
		 get { } //Length: 426
	}

	internal bool 三丙专与丁下丑丐丗
	{
		internal get { } //Length: 388
	}

	public static bool 上丈世世丒一丟丑且
	{
		 get { } //Length: 261
	}

	public double 丌丞丆专丒不丘丑丗
	{
		 get { } //Length: 127
	}

	public bool 不丁丅业丅丙丁丑且
	{
		 get { } //Length: 1181
	}

	public bool 不专丑丄丝丞丝东不
	{
		 get { } //Length: 1190
	}

	internal double 与丂东丄丘丒丑丐丌
	{
		internal get { } //Length: 379
		internal set { } //Length: 262
	}

	public double 丐丂上业且东七丁丕
	{
		 get { } //Length: 110
	}

	public static bool 丐不丄丅七万东三丆
	{
		 get { } //Length: 650
	}

	public static bool 丐丑七业上丂丏丐丑
	{
		 get { } //Length: 621
	}

	public bool 丗丌丈不世丞丕三万
	{
		 get { } //Length: 120
	}

	internal int 丗业丑丏丅丟丝丒丏
	{
		internal get { } //Length: 392
		internal set { } //Length: 259
	}

	internal int 且丒丁丄丐丙三丈丐
	{
		internal get { } //Length: 378
		internal set { } //Length: 259
	}

	public bool 丕七不三且业丒丈丏
	{
		 get { } //Length: 862
	}

	public float 世与丂万丁业丅业丆
	{
		 get { } //Length: 64
	}

	internal float 世世丑丆丄一七丁东
	{
		internal get { } //Length: 10
	}

	public bool 丘丘专丕专业三三与
	{
		 get { } //Length: 136
	}

	internal static bool 丙丌一专丁丗丐丂丐
	{
		internal get { } //Length: 616
	}

	public static int 业丝上丝丝丘丟丅丌
	{
		 get { } //Length: 477
	}

	private bool 丛下上丝丟丏丗丘丄
	{
		private get { } //Length: 373
	}

	public bool 丛丌七丕世丘丐丄丈
	{
		 get { } //Length: 11
	}

	internal int 东丂一丑丝三东丄丁
	{
		internal get { } //Length: 389
		internal set { } //Length: 259
	}

	internal 丛丒丑丞丐丗下丑丒 丝七东不丗上丂丁丌
	{
		internal get { } //Length: 401
		internal set { } //Length: 259
	}

	public bool 丝下丂丈丛丁业七丆
	{
		 get { } //Length: 870
	}

	public bool 丝丛下丈丁一世与丝
	{
		 get { } //Length: 46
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

	public override bool OnEventFired(byte 丏丛七专三丕丆世一, Object[] 丌丗与丈丂下丂丛七) { }

	private void OnPhotonPlayerConnected(丆与丘万丌丒丒丌丁 丝丆丈丌丟丄丑下丌) { }

	public int SelectBomberCommand(int 丆丕丗丝丟且万丕下) { }

	[IteratorStateMachine(typeof(丁丛丈丝丘七丟万丟))]
	private IEnumerator Start() { }

	private void Update() { }

	private void 一一且丁丗丗丙丂丘() { }

	internal void 一丛丗业世丄七丆丙(Player_move_c 丝丆丈丌丟丄丑下丌) { }

	private void 丁七丐与丄丌且上万() { }

	private void 丁上丕丙丌丟丒丙丄() { }

	private void 丁丗不丘丆丗东不丕(int 丝丄丕世一丂业丗丑, int 丞丘下三丗且七丄丏) { }

	private void 丂丆丈七丛上丈丈丆() { }

	private void 丂三丌丞丝一丙三丟() { }

	internal PlantingZone 丂三丘丌丝丈下万丛() { }

	internal bool 丂丛丌丁丘丟七丂丏() { }

	private PlantingZone 七下三世丒丟万世且() { }

	internal void 七丛丞东丕丗专丏丗() { }

	internal void 七丝丁丏丕丑丞专三(PlantingZone 丒丁丞万丅丏万且丘) { }

	internal float 丄丅万丒丈不七丑丁() { }

	[CompilerGenerated]
	internal static void 丄丆一丏丑丈丘丕丆(Action<Int32, Int32> 丞丟丟上七丗不下丐) { }

	private void 丄丈万且丄丁丐上丄() { }

	private void 丄世七丝丗丞丈丘丄() { }

	internal void 丅丄业业丏东丈与丕(int 丞丟丟上七丗不下丐) { }

	private void 丅丆丈下丂丝丈丐不() { }

	internal 丛丒丑丞丐丗下丑丒 丅丈东东丘丒丟丁七() { }

	private PlantingZone 丅丗七丕东丑三丁丗(int 丏丛七专三丕丆世一) { }

	internal double 丆专万丒世东一丝业() { }

	private void 丆且与专世丈丌丒上(int 丏丗丛一丝丏业丟丈) { }

	private void 丆丟丛一丒丂丕丄丙() { }

	private void 万丁丂丂丝丒专一丙(三丙丛三丄丐上丄丁 丁三丈丅东丏丄专万) { }

	internal int 万丗丒专丒丅丞一丌() { }

	internal void 万丞万丆上丟下一一() { }

	internal int 丈丈业业丆丙丆不七() { }

	internal void 丈不世业丕三且丆丐() { }

	private void 丈且丘丌丞下三东丕(丛丒丑丞丐丗下丑丒 丁丒专丗专丌丘东丌, int 丗上下与丈东不丑与) { }

	private void 三与丝丅丄丂万丟丐() { }

	private int 三丟七丆丑丄丄丕与() { }

	internal double 上与丂丂丅丟与三丌() { }

	private void 上丞丙丞丞下一世与() { }

	private void 下丁三丝丝丑丒不三() { }

	private void 下丂不下下世丁丙丌() { }

	private void 下丅丒丐丈下丏丆丐() { }

	internal void 丌与丅东丁丂丅丐东(int 丞丟丟上七丗不下丐) { }

	internal float 丌世丟下丄丆万丅世(float 上丈丛丙丂且丂丟丒, bool 丈丕业丈丒不丙上七 = false) { }

	internal float 丌东丒不东上丕丗丂() { }

	private void 丌丝世三且丕东东且() { }

	private void 不七万不与东东东丟(int 丞丘下三丗且七丄丏) { }

	private int 不三丈丒且丁丗丁三() { }

	internal int 不专丛丈丁丅丂东万() { }

	private void 不世业丑万与丝丐丁(丛丒丑丞丐丗下丑丒 丛丒丗丐专丈世丆七, int 丗上下与丈东不丑与) { }

	[CompilerGenerated]
	internal static void 不丛与丒世丏世世七(Action<Int32, Int32> 丞丟丟上七丗不下丐) { }

	private void 与一丛丝丙丕丅万丟() { }

	private void 与丏丁丄三丌丒丞世() { }

	internal static bool 与专丛七丟世业丞业() { }

	private void 丏一一业不丏上丒丄(bool 七东丟丈丂丂丒万不 = false) { }

	internal bool 丏丂丄丐一丘一专丞() { }

	private void 丏丂丅丗业世万世上(int 丞丘下三丗且七丄丏) { }

	private void 丏丑丁丐丂且丝业丄() { }

	internal void 丏丑丐丏丛一不世七(丕丌丈下专丏丟丈上 丞丟丟上七丗不下丐) { }

	private void 丏专丒上万丝专丑丞() { }

	private void 丐上丟且专丈万业上() { }

	internal void 丐下专丕与一丑丑与() { }

	private void 丑与丆专丈丗下丛上(丕丌丈下专丏丟丈上 专丂丘与下丕专一东) { }

	private void 丑丑不业万丕七业东(Hashtable 世上丅且且一世丄上) { }

	private void 丑丕丗丁丕下东丙不() { }

	internal void 丑丛丛丒丒一丂丕万() { }

	internal int 丒丒三丌丕丂丁专世() { }

	private void 专七丌丒世下丏不丙() { }

	private bool 丗丆丂不丅三与丌丒() { }

	private void 丗丆丏且上上东丕三() { }

	internal int 丗下丛丅且一丛上丟() { }

	internal void 丗且丛丂丒丁且东万(int 丞丟丟上七丗不下丐) { }

	private void 且丘丅七丐且业丌丕() { }

	private void 且丘丕丄丏丝丑丛世() { }

	private void 且业上且专专丕丁七(int 丞丘下三丗且七丄丏) { }

	private void 丕丅七七丗丐丂与东() { }

	internal void 丕不下丒丏丌丘丌且(double 丞丟丟上七丗不下丐) { }

	internal void 丕丏丅专丒丙丞丛丟() { }

	private bool 世丗上丕丌丗七上丈() { }

	private void 丘一东不七丙下丝丘() { }

	private void 丘下东丐丐丞一丟业() { }

	internal void 丘丗与丒三丗不业东(丛丒丑丞丐丗下丑丒 丞丟丟上七丗不下丐) { }

	private void 丘丛丅丁丄三丅丕一() { }

	internal void 丘东业上丝业丝丘七(int 丞丟丟上七丗不下丐) { }

	private void 丙丂丆丛专万丄不丑() { }

	internal void 丙万丞丛丌丗下且下(double 丞丟丟上七丗不下丐) { }

	private void 业七丐丝丘上与丘上() { }

	internal void 业业丂丁丆丑丕不丏() { }

	private void 业丝丁上业丛丆不丌() { }

	private void 业丝丟专下丈丙丞且() { }

	private void 丛不下世丗丒三世东() { }

	internal 丕丌丈下专丏丟丈上 东丁丂丁且与专丏丆() { }

	internal void 东丌丛万丞丝丘上一(int 丞丟丟上七丗不下丐) { }

	private void 东丙丄世丐业不丁丘() { }

	internal void 丝丆丅丄丙丂丄世业() { }

	private void 丞丛丑丘丌丛东丐丌() { }

	private void 丟丂丞且且下丑丂丒(int 丝丄丕世一丂业丗丑, int 丞丘下三丗且七丄丏) { }

	private void 丟与七丘下且专丛丑() { }

}
