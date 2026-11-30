//Type is in global namespace

internal sealed class TeamDuelController : MonoBehaviour, 三上丏丆东丙下丂丐
{
	internal enum 三下丕丐丙丅七下下 : int
	{
		None = 0,
		Start = 1,
		Playing = 2,
		FinishedRound = 3,
		NewRound = 4,
		Finished = 5,
	}

	[CompilerGenerated]
	private sealed class 丒丂丙上丝丄丌丙下 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public TeamDuelController <>4__this; //Field offset: 0x20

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
		public 丒丂丙上丝丄丌丙下(int <>1__state) { }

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

	[CompilerGenerated]
	private sealed class 丝下丟丅世专丁丆丄 : IEnumerable<Object>, IEnumerable, IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		private int <>l__initialThreadId; //Field offset: 0x20
		private float delay; //Field offset: 0x24
		public float <>3__delay; //Field offset: 0x28
		public TeamDuelController <>4__this; //Field offset: 0x30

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
		public 丝下丟丅世专丁丆丄(int <>1__state) { }

		private override bool MoveNext() { }

		[DebuggerHidden]
		private override IEnumerator<Object> System.Collections.Generic.IEnumerable<System.Object>.GetEnumerator() { }

		[DebuggerHidden]
		private override object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

		[DebuggerHidden]
		private override IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

		[DebuggerHidden]
		private override object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private override void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private override void System.IDisposable.Dispose() { }

	}

	internal static TeamDuelController 下万丝丛业丁一丕丁; //Field offset: 0x0
	private const int 且丂一下三丙丞一丝; //Field offset: 0x0
	private const float 丞丆世丛且丏丅丁三; //Field offset: 0x0
	private const float 丞业七万一丞丂上丝; //Field offset: 0x0
	private const float 七丗与丄三万丟丄专; //Field offset: 0x0
	private const float 丄丗且三上丙下三丈; //Field offset: 0x0
	private const int 业业不丆丌三东丑七; //Field offset: 0x0
	private const int 与丁丐丂丘丘丘丟世; //Field offset: 0x0
	[CompilerGenerated]
	private static Action<Int32> 七丝丙丄丝丗三一丁; //Field offset: 0x8
	public 三下丕丐丙丅七下下 roomStatus; //Field offset: 0x20
	private float 丞丌丙丞丏丞丘三世; //Field offset: 0x24
	private bool 丒丅丏且丌丗丕丛丝; //Field offset: 0x28
	private float 专一与七丘丛丄世不; //Field offset: 0x2C
	private float 三世丏东与且世七丌; //Field offset: 0x30
	private float 丙七丅七丄万丂丕丄; //Field offset: 0x34
	private float 丐丂上业且东七丁丕; //Field offset: 0x38
	private PhotonView 丞万下且丄与上且丙; //Field offset: 0x40
	[HideInInspector]
	public bool betsEnabled; //Field offset: 0x48
	[SerializeField]
	internal List<NetworkStartTable> blueTeam; //Field offset: 0x50
	[SerializeField]
	internal List<NetworkStartTable> redTeam; //Field offset: 0x58
	public List<丆与丘万丌丒丒丌丁> connectingBlueTeam; //Field offset: 0x60
	public List<丆与丘万丌丒丒丌丁> connectingRedTeam; //Field offset: 0x68
	internal List<NetworkStartTable> 丟三丒一丆业丗丈三; //Field offset: 0x70
	private List<丆与丘万丌丒丒丌丁> 丐丅丛七丏丈丟七且; //Field offset: 0x78
	public bool playerStarted; //Field offset: 0x80
	public int myTeamInDuel; //Field offset: 0x84
	private bool 一丂且丈丏万下东七; //Field offset: 0x88
	private string 万丕丁不不丆丒丁丟; //Field offset: 0x90
	public int roundsPlayed; //Field offset: 0x98
	private Int32[] 丙丒丌业丙上丈丁与; //Field offset: 0xA0
	public bool finalRound; //Field offset: 0xA8
	private bool 丙丌丐丕且丈世东丐; //Field offset: 0xA9
	public bool isGo; //Field offset: 0xAA
	public bool showGoInterface; //Field offset: 0xAB
	public bool goInterfaceShowed; //Field offset: 0xAC
	private bool 丟东丌丄丑丏世丐丅; //Field offset: 0xAD
	private float 丟万丅业丌万丆一与; //Field offset: 0xB0
	public bool myPlayerDead; //Field offset: 0xB4
	public bool roundEndFade; //Field offset: 0xB5
	private float 丑不业东丈丗丙丙丐; //Field offset: 0xB8
	private bool 丏东三丏丕专下丈专; //Field offset: 0xBC
	public bool spectatorModeStarted; //Field offset: 0xBD

	internal static event Action<Int32> 七丝丙丄丝丗三一丁
	{
		[CompilerGenerated]
		internal add { } //Length: 223
		[CompilerGenerated]
		internal remove { } //Length: 223
	}

	public bool 丄丒丘丏丗丂丒丏丗
	{
		 get { } //Length: 26
	}

	public TeamDuelUI 三与丆专丙业丄丗不
	{
		 get { } //Length: 151
	}

	public int 上七丟丕丁一专丝丞
	{
		 get { } //Length: 229
	}

	public int 下丝万专丅丛丝世七
	{
		 get { } //Length: 229
	}

	public float 丌丞丆专丒不丘丑丗
	{
		 get { } //Length: 6
	}

	public bool 与丄丘万东丝东东丒
	{
		 get { } //Length: 393
		 set { } //Length: 369
	}

	public bool 丑丑专万丗不丐丌丌
	{
		 get { } //Length: 67
	}

	public bool 世丄丌丐丂不丁丆丈
	{
		 get { } //Length: 64
	}

	private static int 丘且丒丄上丞丁丕专
	{
		private get { } //Length: 102
	}

	public 三下丕丐丙丅七下下 丝丌丛世丆丗专丟丂
	{
		 get { } //Length: 260
		 set { } //Length: 365
	}

	public TeamDuelController() { }

	private void Awake() { }

	public int get_blueTeamWins() { }

	public bool get_calculateRatingOnNullPlayer() { }

	public bool get_canPause() { }

	public TeamDuelUI get_duelUI() { }

	public bool get_isMaster() { }

	public int get_redTeamWins() { }

	public 三下丕丐丙丅七下下 get_roomStatusGlobal() { }

	public bool get_spawnSide() { }

	public float get_timeLeft() { }

	private void OnDestroy() { }

	public override bool OnEventFired(byte 丏丛七专三丕丆世一, Object[] 丌丗与丈丂下丂丛七) { }

	public bool OnMyPlayerKilled() { }

	private void OnPhotonPlayerConnected(丆与丘万丌丒丒丌丁 丝丆丈丌丟丄丑下丌) { }

	public void set_roomStatusGlobal(三下丕丐丙丅七下下 丞丟丟上七丗不下丐) { }

	public void set_spawnSide(bool 丞丟丟上七丗不下丐) { }

	private void Update() { }

	private void 丂丝丐丟东丘世丝上() { }

	private int 七一丑专丅丟万丈丕() { }

	private void 七丘且不丒业与丝与() { }

	internal void 丄丘且七丁丈上丁丆() { }

	private int 丅丛丁丞专丝丙丂东() { }

	private void 丆上丝丒丙丐世丌丐(bool 且丞丘丕丂专丙丝丝 = false) { }

	private void 丆丐丈丈世丐一丟丆() { }

	private bool 万业七上丙丆丄且专() { }

	internal void 三丄丐下丑丒三业丂() { }

	private static int 三丞丝丛丞丄丌丈下() { }

	[IteratorStateMachine(typeof(丒丂丙上丝丄丌丙下))]
	private IEnumerator 上丟丒丐不丁一丙世() { }

	private void 下丂丟不丏丌丒下丝(int 丏丗丛一丝丏业丟丈, int 不丗丅丈与丒且丂丛, int 上丙丁专丐丘一与丘, int 丙丐丐丄丙业三业丂, Int32[] 丈下丞上丄丌丆丌丅) { }

	internal void 下丄专丆丈丅丄丛丁() { }

	[IteratorStateMachine(typeof(丝下丟丅世专丁丆丄))]
	internal IEnumerable 下丄专丆丈丅丄丛丁(float 丄专丄世与与丆丏丙) { }

	internal void 下专丕丑七东七七丏(float 且丆万一且东丘丒一) { }

	private void 不丏丐业丄丈专丏丌() { }

	private void 不丏丝丅丂七丙丌丐(三下丕丐丙丅七下下 丁丁世丛专且丈与丙) { }

	private void 不世业丑万与丝丐丁() { }

	internal void 不东丑丟丁万丏一丈() { }

	internal void 与下一丆下万与丘丌(int 丒丌丈丑三丂丘丘丐, int 丟丆万丝丁丕丗三丛, int 丆丕丗丝丟且万丕下) { }

	internal void 丏丏丗业东七东丛万(float 丞业七万一丞丂上丝) { }

	internal void 丐一丁丟三不丕丐三(UISprite[] 且上丐丈上东丂业世) { }

	[CompilerGenerated]
	internal static void 丒不丞丐世七不丐业(Action<Int32> 丞丟丟上七丗不下丐) { }

	private void 丒专下丂丛丅丞丕东(float 丞丐丞丕丙丟丐专丛, float 丞业七万一丞丂上丝) { }

	[CompilerGenerated]
	internal static void 丗丂丟丑丐不一三丆(Action<Int32> 丞丟丟上七丗不下丐) { }

	internal void 丕丝丞丂丁世丟上丑() { }

	internal void 世丂专不丕不丄东丛(float 丞业七万一丞丂上丝) { }

	private void 丙丑丑丕丘丗丙丟丟() { }

	internal void 业丌丒丑三三且丞三() { }

	private bool 业丘丒且丗专东丛丝() { }

	private void 丛丛一丐丟丈万丝丙() { }

	internal void 丝与丏丈不丅万万丁() { }

	private void 丝丙丕丏世世丐丘丙(bool 下丛万丄丈一丗丘丕) { }

}
