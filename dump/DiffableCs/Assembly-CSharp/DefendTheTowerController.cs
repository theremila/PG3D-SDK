//Type is in global namespace

internal sealed class DefendTheTowerController : VTableHolder, 丌三业丗丞与丕下丅
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<Boolean> <>9__155_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal bool 三三丕丈一丛世不专() { }

	}

	public enum 丅丙丑丑丘上丘丁丝 : byte
	{
		None = 0,
		Waiting = 1,
		Briefing = 2,
		Wave = 3,
		Preparation = 4,
		EndNotification = 5,
		End = 6,
	}

	[CompilerGenerated]
	private sealed class 下丏丝丟世东丆丅世 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public DefendTheTowerController <>4__this; //Field offset: 0x20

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
		public 下丏丝丟世东丆丅世(int <>1__state) { }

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
	private sealed class 丟丒万业丏丗丞丕丅 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		private PlayerArrowToPortalController <arrow>5__2; //Field offset: 0x20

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
		public 丟丒万业丏丗丞丕丅(int <>1__state) { }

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

	internal enum 丟丕丛东丈丆丘不丏 : byte
	{
		None = 0,
		WavesDone = 1,
		PlayersDead = 2,
		TargetDestroyed = 3,
	}

	private const string 与丙丐三三专丆丛丌; //Field offset: 0x0
	public static DefendTheTowerController Instance; //Field offset: 0x0
	private const int 下丙丝丈业东丘丙丗; //Field offset: 0x0
	private readonly string 丌三世丌丘丆丛万丛; //Field offset: 0x30
	public List<DefendTheTowerWaveBonus> waveBonuses; //Field offset: 0x38
	public Dictionary<String, DefendTheTowerMobSettings> mobsSettings; //Field offset: 0x40
	public List<DefendTheTowerWave> waves; //Field offset: 0x48
	internal List<丈七丟世丌丅且丌东> 业东东万丗丗不丛丑; //Field offset: 0x50
	public DefendTheTowerTrainParams trainParams; //Field offset: 0x58
	public float respawnTimer; //Field offset: 0x60
	public int livesAmount; //Field offset: 0x64
	public int livesRestoration; //Field offset: 0x68
	public float knockoutTime; //Field offset: 0x6C
	public float revivingTime; //Field offset: 0x70
	public float autoRespawnTimer; //Field offset: 0x74
	public float injuryHealingTime; //Field offset: 0x78
	public float injuryDamagePercent; //Field offset: 0x7C
	public int firstWaveDelay; //Field offset: 0x80
	public int waveDelay; //Field offset: 0x84
	public int mobSelfKillTimer; //Field offset: 0x88
	internal 上丕丂业丈丐七丆上 且丐丐世丅不三丑丈; //Field offset: 0x90
	private AttackingWaves 丒丐丞丛东三丐业下; //Field offset: 0xD0
	internal 专一丁不丞七七丆丝 丁丄丂三丏与丞一丏; //Field offset: 0xD8
	internal 专丐一七丅丙丟与丞 万丙丞丂丘专专丘与; //Field offset: 0xE0
	internal 与丆世丂丈世专丐业 丗丛上丄丛丄丁丂丞; //Field offset: 0xE8
	internal 与丆世丂丈世专丐业 上丙丁丘丆万丆一世; //Field offset: 0xF0
	internal 与丆世丂丈世专丐业 丞丝世与且专丅丄丌; //Field offset: 0xF8
	internal 与丆世丂丈世专丐业 不丗丂且上丅不丅万; //Field offset: 0x100
	internal 与丆世丂丈世专丐业 丁一不丂丛丘丞丏丙; //Field offset: 0x108
	internal 与丆世丂丈世专丐业 下上世业业丁丛万丞; //Field offset: 0x110
	internal 与丆世丂丈世专丐业 丗丏世东东专专不丞; //Field offset: 0x118
	private Dictionary<Int32, 与丆世丂丈世专丐业> 下一丟七不丐专且与; //Field offset: 0x120
	internal bool 上万丆丏一丅丄不丝; //Field offset: 0x128
	private int 不且与专万东丝丕丟; //Field offset: 0x12C
	private bool 丁专丞丑丛丄丁丒丐; //Field offset: 0x130
	private float 且东丞丑万东东世丗; //Field offset: 0x134
	private 丗丄丗丐丟且丈不万[] 七丛专丆丛丁三世丏; //Field offset: 0x138
	internal int 七丕不一丐丏丒丁业; //Field offset: 0x140
	internal int 业丕世丗丛丅七丅东; //Field offset: 0x144
	internal int 专丄丗三丁丂业丏丒; //Field offset: 0x148
	internal float 丒丙东三丂东业上丂; //Field offset: 0x14C
	internal List<DefendTheTowerScoreEventData> 丝丟不丟一丄丌丏丑; //Field offset: 0x150
	internal 丘不丏丌丞世丏三丟 丘丕丄丁世三万与丅; //Field offset: 0x158
	private float 丁下且丟丗丐三丂七; //Field offset: 0x160
	private float 丒丒与丕丈不与上丑; //Field offset: 0x164
	private List<String> 丝丌万业不丘丞丙丅; //Field offset: 0x168
	internal 下七丈丑业万一丛丟 丟丝不世丒丙丄丁不; //Field offset: 0x170
	[SerializeField]
	internal List<业丒丕一丝丐丄丝丆> squadInfo; //Field offset: 0x178
	private bool 丛且丝丅丑上丂东与; //Field offset: 0x180
	private Dictionary<与丆世丂丈世专丐业, Double> 丘丄丏且丅丆一上丂; //Field offset: 0x188
	private Dictionary<Int32, String> 丁三丁丈丐世三丕不; //Field offset: 0x190
	private bool 三上丆一丄丕丝丌丏; //Field offset: 0x198
	private int 丙丄丏专丝丝丟丘丒; //Field offset: 0x19C
	private float 丏三东丏丁丘丅不与; //Field offset: 0x1A0
	private readonly Dictionary<BaseBot, Single> 丆上丘丄丏丒丗丅丂; //Field offset: 0x1A8
	private readonly List<BaseBot> 丅丒不世且丟丏与下; //Field offset: 0x1B0
	private 丅丙丑丑丘上丘丁丝 丈下七丝下东丒不下; //Field offset: 0x1B8
	private float 丕丁丗万丒业与业丂; //Field offset: 0x1BC
	private int 丏丏丅丌与一且东专; //Field offset: 0x1C0
	private string 与一东不丄丒东三专; //Field offset: 0x1C8

	internal double 一丗不丄丆丅万丅丗
	{
		internal get { } //Length: 392
	}

	internal int 丄丏丝丗丘丛丄丙丞
	{
		internal get { } //Length: 386
		internal set { } //Length: 259
	}

	internal int 丄丘丏丑万东不丒且
	{
		internal get { } //Length: 32
	}

	internal int 丅丕下上专与丗丝三
	{
		internal get { } //Length: 250
		internal set { } //Length: 227
	}

	private bool 丆丆丛丙七上丒丅丆
	{
		private get { } //Length: 143
	}

	internal static int 丆丗丑丝下三不丄丘
	{
		internal get { } //Length: 386
	}

	internal int 丆丙与丗与丟丈丁上
	{
		internal get { } //Length: 31
	}

	internal bool 三东与丂万丘七丑东
	{
		internal get { } //Length: 11
	}

	public double 上丛丒世丆丌丌丁丒
	{
		 get { } //Length: 101
	}

	internal bool 上丟一丈上且丙丂丕
	{
		internal get { } //Length: 262
		internal set { } //Length: 244
	}

	private bool 下丅丈丑丐丒丗丒与
	{
		private get { } //Length: 3
	}

	internal float 下业业丑一丙丅世丏
	{
		internal get { } //Length: 112
	}

	public bool 丌丁且丕业专三丟且
	{
		 get { } //Length: 67
	}

	private bool 丌上且丂丝丗一丘业
	{
		private get { } //Length: 341
	}

	internal bool 不丆且丂专一丞专丏
	{
		internal get { } //Length: 83
	}

	internal 丅丙丑丑丘上丘丁丝 与丈丛丗丄丆丝丏丘
	{
		internal get { } //Length: 8
	}

	private bool 丐丟上世丁下丘丏丝
	{
		private get { } //Length: 23
	}

	internal int 丘下丝丕不丞丌七丘
	{
		internal get { } //Length: 32
	}

	private static DefendTheTowerController() { }

	public DefendTheTowerController() { }

	private void Awake() { }

	public void FillAllValues() { }

	public bool get_canPause() { }

	public double get_timeLeftToWave() { }

	private void OnDestroy() { }

	public override bool OnEventFired(byte 东三丑丗丟丟丑丘与, Object[] 丐丂丑丁且上一三丟) { }

	public void RegisterKillWithWeaponCategory(int 丘专丅三丝丞世丒丄) { }

	private void Update() { }

	internal void 一丁丆丆丒丝丗不丄() { }

	private void 一丆东业丘丘下专丝() { }

	private void 一丈世丞丌丞丙业东() { }

	internal static string 一丕丕丗丛丆丟丏三() { }

	private void 丁丏丕丏丘丆丝丟丐() { }

	internal int 丁丕一且丞丞与世丑() { }

	internal bool 丂与与丁丈丛丒万丗() { }

	private void 丂东万丗丅丝三丟丄() { }

	private static int 七一东丞东世专丏丕(List<Int32> 丝丒丂丕丞丂丐七丙, Random 专丆丛一一丏丕丝丌) { }

	private void 七丁丒丗丟丂上丈万(丗七丑丑丐丒丏东丏 上丆世丑丙丁丆三丁) { }

	private void 七丅业丘丕丈丁下丛() { }

	internal int 七不丂丝丛丆丟丌丟() { }

	internal Nullable<丒丙世丕一专丕三丕> 七丛万专业丙丆丒丞(int 东三丑丗丟丟丑丘与) { }

	private void 丄丈丑万且丆丅丈万() { }

	private void 丄专东丏丏丟业丙七(string 丕东丑丘业丘丞东丄, out 与丆世丂丈世专丐业 一丁七丟世丕丂丛丛) { }

	internal float 丅丆丗丅丄丕专世丙() { }

	internal DefendTheTowerMobSettings 丅下三丞丘专丕丙丆(string 三丄丛丛丌丂三丂丏) { }

	private static 丙丙丌丗丘下七业丆 丅丏丐万丝丏三三上(上丁不丌丗不不不丅 丅丟七丌丄不丛丏业, Random 专丆丛一一丏丕丝丌) { }

	internal void 丅世业与三丄丙丙东() { }

	private void 丆七三丑七丄三不丆() { }

	private 与丆世丂丈世专丐业 丆下丐丝丝丈专不且(string 丏业一丈下东业丛不) { }

	private bool 丈丙丘丗丞丙丄丘万() { }

	internal void 丈丝不丗丌丘世丏丈(string 丘业丑丕丕丅丙与不, float 丏一丒上丛丝丏三丌) { }

	internal int 三丞且丌丂丛业不丐() { }

	private void 上下丘丌上且丝丝丈() { }

	private void 上丐丒丑丒下不七丁() { }

	internal double 上专丕丛上丙业丐丄() { }

	internal void 下上丒世七专丒丕业() { }

	internal bool 下丏丂丗丝且丐丑丒() { }

	private bool 丌丈丝丁一东丏丆丆() { }

	private void 丌业下丒三丁丄东丁() { }

	internal 丅丙丑丑丘上丘丁丝 不丒丘世世上丙丘丘() { }

	internal 丈七丟世丌丅且丌东 不丕丙丝丞丟业不丐(byte 东三丑丗丟丟丑丘与) { }

	private void 不丛世万且一丛丕丛() { }

	internal void 不丟丏丒丁丈丈上丒() { }

	private void 与丁丏万一专丞丈丆(丅丙丑丑丘上丘丁丝 上丈丂丒丒丆丑丝东) { }

	internal 丅丙丑丑丘上丘丁丝 与上不丒丘世丕三丈() { }

	private void 丐不丝业丆丑丂且丑() { }

	private void 丐丗丅业丑丙丟丅丏() { }

	private 丗丄丗丐丟且丈不万[] 丐丝东丙七丒丅丟丂() { }

	internal void 丑丌与丒丙丞丂七三() { }

	internal void 丑且丟丙丟专丕丙丁(AttackingWaves 丞丟丙丅下万丒丙七) { }

	private void 丑丟丑丅丅丑丒且丑() { }

	private void 丒七下丁丛万丐丑丅(Hashtable 专丌世世一丝丙丁丂) { }

	internal void 丒丗丁丕丞世丒七与() { }

	internal static int 丒业丅丘丟万丂丘丒() { }

	internal 与丙丏丈业丐丈丑丛[] 专丄与丙丞万丈丁丛(Byte[] 丅不不七丗丆不丆丈) { }

	internal void 专业世丈丝丑丒一且(string 丝丟丟下七丟三且丞) { }

	internal void 专业世丈丝丑丒一且(int 丘专丅三丝丞世丒丄) { }

	private bool 丗丙丙丐丘丐东且丁() { }

	private void 丗业世丞丈丞丙丄丑(与丆世丂丈世专丐业 丟丛丘专万丞丐丗丂) { }

	internal void 且不丐丒丈丙一丗丙(string 世丅上东东下丒万丟) { }

	internal void 且丒与丅丁丑世三三(bool 丞丟丙丅下万丒丙七) { }

	internal List<上丕丂业丈丐七丆上> 丕丂丗丕丅丛丅丗丟() { }

	private int 丕丆丝丕三丒丌丅丛(string 世丅上东东下丒万丟) { }

	internal void 丕下业丆东上丈丙丕(int 丞丟丙丅下万丒丙七) { }

	internal void 丕丑丈丗世下丟丆丗() { }

	[CompilerGenerated]
	private void 世丁丈世不丒丂丌一() { }

	internal void 世业且七丏丏丛专丕(int 丞丟丙丅下万丒丙七) { }

	internal void 世丟丗丐丙丂丗丆丏() { }

	internal static List<丅万丐丐丆业丝丁三> 丘不上丌丟丐丝丗业(丗七丑丑丐丒丏东丏 丌丑丛与不丙丟不与) { }

	internal bool 丘丛丝丘丗丁专一丛() { }

	private void 丙一专与丒丁上下丘() { }

	[IteratorStateMachine(typeof(丟丒万业丏丗丞丕丅))]
	private IEnumerator 丙世丌且上丒丑下丕() { }

	private void 丙世东专丆丝东丞丄() { }

	[IteratorStateMachine(typeof(下丏丝丟世东丆丅世))]
	private IEnumerator 丙东世专丟七丅丞与() { }

	private void 业丁丛与丌丐丌丒丌() { }

	internal Byte[] 业丛不专丘丐下一丒(string 世丅上东东下丒万丟, int 丌专丌丑一七丏三万) { }

	internal void 丛丁丄下丈丈丄丒丈(丗丄丗丐丟且丈不万 丂丑下丌丌专东下三) { }

	private void 丛丏与丟丁七丐东丙(BaseBot 丗上丟丙丏且七丒万) { }

	private bool 丛丝业丒东丆三丂丞() { }

	internal void 东一东一丑一丙与三() { }

	internal static List<DefendTheTowerWave> 东丆丐丄世丆业业丏(丗七丑丑丐丒丏东丏 丌丑丛与不丙丟不与) { }

	internal void 东丈丗东丛丙丐丆丐() { }

	internal void 东丘丂东丙东东与丈() { }

	internal void 东丙丝丘丄七丁丒与() { }

	internal void 丝上丌万丛一下丙七() { }

	internal int 丝上丗丙丒不下七丞() { }

	internal void 丞丐丑丏下丕丆丂丕(丗丄丗丐丟且丈不万 丂丑下丌丌专东下三) { }

	internal int 丞丒世一丝业七七丙() { }

	private void 丞专丌丙业丟丐丗东() { }

	internal void 丟丄万不丕丅丄丙丝(丟丕丛东丈丆丘不丏 七丑丛与丄下七丅且) { }

}
