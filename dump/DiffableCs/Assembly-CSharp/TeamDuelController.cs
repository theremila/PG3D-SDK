//Type is in global namespace

internal sealed class TeamDuelController : MonoBehaviour, 丌三业丗丞与丕下丅
{
	[CompilerGenerated]
	private sealed class 丅丅丙丞丁万丆丘丕 : IEnumerator<Object>, IEnumerator, IDisposable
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
		public 丅丅丙丞丁万丆丘丕(int <>1__state) { }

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
	private sealed class 丏丌丘丆业不万一丝 : IEnumerable<Object>, IEnumerable, IEnumerator<Object>, IEnumerator, IDisposable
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
		public 丏丌丘丆业不万一丝(int <>1__state) { }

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

	internal enum 且丒丁且三丗三上专 : int
	{
		None = 0,
		Start = 1,
		Playing = 2,
		FinishedRound = 3,
		NewRound = 4,
		Finished = 5,
	}

	internal static TeamDuelController 上业三三专丝世业世; //Field offset: 0x0
	private const int 丘丗丙七丝不一丛万; //Field offset: 0x0
	private const float 丏世丅丐丒不七丆丆; //Field offset: 0x0
	private const float 业丏丝不业丆上丌丝; //Field offset: 0x0
	private const float 与业丙丆丕丕万与丛; //Field offset: 0x0
	private const float 丟下丐一丁不丕丝与; //Field offset: 0x0
	private const int 三丌下丁丁丂七丁世; //Field offset: 0x0
	private const int 丞业世下丙丆丗丄三; //Field offset: 0x0
	[CompilerGenerated]
	private static Action<Int32> 丌丘丌业万丘丛七与; //Field offset: 0x8
	public 且丒丁且三丗三上专 roomStatus; //Field offset: 0x20
	private float 丂东世丕且一丞丁丈; //Field offset: 0x24
	private bool 丅下丄与丄丄且丈丙; //Field offset: 0x28
	private float 丛下东业丅丑丙丝不; //Field offset: 0x2C
	private float 丝世不下丛丕丁丂丏; //Field offset: 0x30
	private float 万丟丂丌丕东丈七东; //Field offset: 0x34
	private float 丁丑一丁丅丝与丞丝; //Field offset: 0x38
	private PhotonView 世丄与丛丌丑且世业; //Field offset: 0x40
	[HideInInspector]
	public bool betsEnabled; //Field offset: 0x48
	[SerializeField]
	internal List<NetworkStartTable> blueTeam; //Field offset: 0x50
	[SerializeField]
	internal List<NetworkStartTable> redTeam; //Field offset: 0x58
	public List<丐下丏丘三丙上三三> connectingBlueTeam; //Field offset: 0x60
	public List<丐下丏丘三丙上三三> connectingRedTeam; //Field offset: 0x68
	internal List<NetworkStartTable> 丞丟丘丏丈七丂且丒; //Field offset: 0x70
	private List<丐下丏丘三丙上三三> 下上不丈丐丄丅丅丌; //Field offset: 0x78
	public bool playerStarted; //Field offset: 0x80
	public int myTeamInDuel; //Field offset: 0x84
	private bool 专丑丝丈丁丄万丌丟; //Field offset: 0x88
	private string 丗丂丈丗专专丂丙丄; //Field offset: 0x90
	public int roundsPlayed; //Field offset: 0x98
	private Int32[] 丝丄丌丞丗丁丁丝丝; //Field offset: 0xA0
	public bool finalRound; //Field offset: 0xA8
	private bool 丕丈丙三下丗万东一; //Field offset: 0xA9
	public bool isGo; //Field offset: 0xAA
	public bool showGoInterface; //Field offset: 0xAB
	public bool goInterfaceShowed; //Field offset: 0xAC
	private bool 下丐丗与业丏丆丟丟; //Field offset: 0xAD
	private float 丝丐丐丁丕丑丑且丙; //Field offset: 0xB0
	public bool myPlayerDead; //Field offset: 0xB4
	public bool roundEndFade; //Field offset: 0xB5
	private float 与丑丈丐一丝丗丘丘; //Field offset: 0xB8
	private bool 丟丒丅丄丛三丑丂不; //Field offset: 0xBC
	public bool spectatorModeStarted; //Field offset: 0xBD

	internal static event Action<Int32> 丌丘丌业万丘丛七与
	{
		[CompilerGenerated]
		internal add { } //Length: 223
		[CompilerGenerated]
		internal remove { } //Length: 223
	}

	public int 丁丈丕丏七丙丌丏七
	{
		 get { } //Length: 229
	}

	public float 丁上丙丌不业丆丒丗
	{
		 get { } //Length: 6
	}

	public bool 丆一丈东丟丛丘丘丆
	{
		 get { } //Length: 64
	}

	public TeamDuelUI 丆丘丒丞上万东丝下
	{
		 get { } //Length: 151
	}

	public bool 丌丁且丕业专三丟且
	{
		 get { } //Length: 67
	}

	private static int 不三三丄丁与且丙丅
	{
		private get { } //Length: 102
	}

	public bool 与丒七东业丘丙世丑
	{
		 get { } //Length: 26
	}

	public bool 丑丂下丑丞七丑下上
	{
		 get { } //Length: 393
		 set { } //Length: 369
	}

	public 且丒丁且三丗三上专 专世丅一不丘上丏世
	{
		 get { } //Length: 260
		 set { } //Length: 365
	}

	public int 丘丗上丄丞丏上丟丘
	{
		 get { } //Length: 229
	}

	public TeamDuelController() { }

	private void Awake() { }

	public int get_blueTeamWins() { }

	public bool get_calculateRatingOnNullPlayer() { }

	public bool get_canPause() { }

	public TeamDuelUI get_duelUI() { }

	public bool get_isMaster() { }

	public int get_redTeamWins() { }

	public 且丒丁且三丗三上专 get_roomStatusGlobal() { }

	public bool get_spawnSide() { }

	public float get_timeLeft() { }

	private void OnDestroy() { }

	public override bool OnEventFired(byte 东三丑丗丟丟丑丘与, Object[] 丐丂丑丁且上一三丟) { }

	public bool OnMyPlayerKilled() { }

	private void OnPhotonPlayerConnected(丐下丏丘三丙上三三 一丐丈世丐世丙丙一) { }

	public void set_roomStatusGlobal(且丒丁且三丗三上专 丞丟丙丅下万丒丙七) { }

	public void set_spawnSide(bool 丞丟丙丅下万丒丙七) { }

	private void Update() { }

	private int 丂丏丏丁万丞丗一万() { }

	private void 七专七三一不丆三丞() { }

	private static int 丅丑丌丟三丘丞丞丌() { }

	internal void 丅专丑丒上一三丏丄(float 业丏丝不业丆上丌丝) { }

	internal void 丆专丏丛丅丁万丕下() { }

	private void 万上专丄专丐丟丒丐() { }

	internal void 三丅世东丑丙世丘丈() { }

	internal void 三上三丛丂丛丂专丟() { }

	[CompilerGenerated]
	internal static void 下万不丘丂丙一业丛(Action<Int32> 丞丟丙丅下万丒丙七) { }

	[IteratorStateMachine(typeof(丅丅丙丞丁万丆丘丕))]
	private IEnumerator 下丗丕七七丛下丘丏() { }

	private void 不丂三丁东丘丆丛三() { }

	private void 与丈丑丆七丘世丁丝() { }

	internal void 丑丛丝丘世东丝丏东(UISprite[] 丘丅丁丁丝丅丒丂丅) { }

	private bool 丒七下丈丆丑丌丒丌() { }

	internal void 专三丒丛丞丗不丅丏(float 丞万下上丒七丅丒丒) { }

	internal void 且丅下三丈下且业丝() { }

	private void 丕丁业专丕丄丝与上(float 丙世万丟丞丅上与丂, float 业丏丝不业丆上丌丝) { }

	private void 丕丂下丑丟上一专丅(bool 一丕丝且丌业丕不业) { }

	internal void 丕丕丌业与丄丂丟丏() { }

	private bool 丕世丘丐丘与丙丁且() { }

	[CompilerGenerated]
	internal static void 世丅且丐丕业丄丗业(Action<Int32> 丞丟丙丅下万丒丙七) { }

	internal void 世丈世且丗一丅与一(int 丏东丂丘世不丝丙一, int 上世丗丕丈丗下丝丕, int 丘七丕且世七丕专丛) { }

	private void 世三三丗三丌丘且丕() { }

	private int 世丌丏丐且丒一万丈() { }

	private void 世与丆丑丐丑专与丏() { }

	internal void 丘丅东丌丄专丅业上(float 业丏丝不业丆上丌丝) { }

	private void 业丒丆下丑万七业下(int 不丑世丅丝丐丏丘丂, int 丒三一与丏丙东一不, int 上业与上丝东丛与丁, int 丕丏丟世丐丒七且三, Int32[] 下丟丏丘丅丞丘丞下) { }

	[IteratorStateMachine(typeof(丏丌丘丆业不万一丝))]
	internal IEnumerable 丛七丅一上且万三丅(float 丘丗丙上且三丒丏丛) { }

	internal void 丛七丅一上且万三丅() { }

	private void 东丗七且丗丙丅东丂(且丒丁且三丗三上专 上丌丗不丏业丙且丂) { }

	private void 东丗与世丝丆丒丂与() { }

	internal void 丝上下专丆丅丙世丘() { }

	private void 丟丄万不丕丅丄丙丝(bool 丌不丐丆东丛丆世丑 = false) { }

}
