//Type is in global namespace

internal sealed class DefendTheTowerController : VTableHolder, 三上丏丆东丙下丂丐
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<Boolean> <>9__155_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal bool 三与丈丙丑丕万专丗() { }

	}

	[CompilerGenerated]
	private sealed class 丆业丞万丛丆三丒世 : IEnumerator<Object>, IEnumerator, IDisposable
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
		public 丆业丞万丛丆三丒世(int <>1__state) { }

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

	public enum 丐业与丆丅丈丙不丄 : byte
	{
		None = 0,
		Waiting = 1,
		Briefing = 2,
		Wave = 3,
		Preparation = 4,
		EndNotification = 5,
		End = 6,
	}

	internal enum 丛丒丑丞丐丗下丑丒 : byte
	{
		None = 0,
		WavesDone = 1,
		PlayersDead = 2,
		TargetDestroyed = 3,
	}

	[CompilerGenerated]
	private sealed class 丛且世不一丘丄丟丏 : IEnumerator<Object>, IEnumerator, IDisposable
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
		public 丛且世不一丘丄丟丏(int <>1__state) { }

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

	private const string 七丗丏世三丌丐上丕; //Field offset: 0x0
	public static DefendTheTowerController Instance; //Field offset: 0x0
	private const int 丟丈丕丘丙丂丘丛上; //Field offset: 0x0
	private readonly string 三丙丂丐丌丒丘丝丘; //Field offset: 0x30
	public List<DefendTheTowerWaveBonus> waveBonuses; //Field offset: 0x38
	public Dictionary<String, DefendTheTowerMobSettings> mobsSettings; //Field offset: 0x40
	public List<DefendTheTowerWave> waves; //Field offset: 0x48
	internal List<丝业丙上丏上丛下下> 丑丏世七丘丏万世上; //Field offset: 0x50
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
	internal 丂七丙丟丛东丄丑丑 丞下丞不丞丛丟一丅; //Field offset: 0x90
	private AttackingWaves 丅丛且业丄丌丐丄不; //Field offset: 0xD0
	internal 丌丁丄丟丝世且专丄 丘丅七丏七丈不七丁; //Field offset: 0xD8
	internal 丝一丂丝丛丟丄丆一 丈丐丙丏丆丘丁世丙; //Field offset: 0xE0
	internal 丏与丝上丗丁世丑世 上丛丐丂丁丝丛丆丐; //Field offset: 0xE8
	internal 丏与丝上丗丁世丑世 与丅专专丄丌丒丄丅; //Field offset: 0xF0
	internal 丏与丝上丗丁世丑世 下专业上丛一世七丆; //Field offset: 0xF8
	internal 丏与丝上丗丁世丑世 一丝东丞丒丕一丆丄; //Field offset: 0x100
	internal 丏与丝上丗丁世丑世 丛丟万丛丕丛丒丝丁; //Field offset: 0x108
	internal 丏与丝上丗丁世丑世 丏万丂专丑丗丒丝丏; //Field offset: 0x110
	internal 丏与丝上丗丁世丑世 且丈业丛丆下与七世; //Field offset: 0x118
	private Dictionary<Int32, 丏与丝上丗丁世丑世> 业丄丂专丂上世专丗; //Field offset: 0x120
	internal bool 丞丙东业丛丟丈丁丟; //Field offset: 0x128
	private int 且丁丐丆丂丌下业七; //Field offset: 0x12C
	private bool 丒丈丒丘与专丘业丄; //Field offset: 0x130
	private float 丈丄七专丗下丙丟世; //Field offset: 0x134
	private 世七丗丙丂丁与世与[] 丏丆七三一丙丆世且; //Field offset: 0x138
	internal int 不丏与丗一万丒丈一; //Field offset: 0x140
	internal int 丕专下上与丑上下东; //Field offset: 0x144
	internal int 专东一丁丌丙丛丂丑; //Field offset: 0x148
	internal float 丒丂且丂丘丒丂专丟; //Field offset: 0x14C
	internal List<DefendTheTowerScoreEventData> 七世丝丏丈与丝下不; //Field offset: 0x150
	internal 丄丟丈丑丟丕丛丛专 丟七丅三丐丘上丘且; //Field offset: 0x158
	private float 丑丘与业丙七三丁丁; //Field offset: 0x160
	private float 下丒七丛丐丒丅丝丛; //Field offset: 0x164
	private List<String> 专与业丕丘丈丞丐不; //Field offset: 0x168
	internal 东丏丘世丏三丐三丘 万丐专丘丐丕丁丂丁; //Field offset: 0x170
	[SerializeField]
	internal List<丂世东且上丝丆一不> squadInfo; //Field offset: 0x178
	private bool 不丐下七不丄丒丁丂; //Field offset: 0x180
	private Dictionary<丏与丝上丗丁世丑世, Double> 下丐丘业丏丏丂丛丛; //Field offset: 0x188
	private Dictionary<Int32, String> 东且丝丒东丗不丐三; //Field offset: 0x190
	private bool 丗丝丌专丘下丛丗东; //Field offset: 0x198
	private int 丗下丁世丗东丅丐世; //Field offset: 0x19C
	private float 丘丁一丕七七东世七; //Field offset: 0x1A0
	private readonly Dictionary<BaseBot, Single> 丟丆丌丏丂丙下丒丅; //Field offset: 0x1A8
	private readonly List<BaseBot> 丐丁上丞丆东万丁丐; //Field offset: 0x1B0
	private 丐业与丆丅丈丙不丄 丁专业丟专丌丗丑专; //Field offset: 0x1B8
	private float 丐与丗业丏三丙丏丙; //Field offset: 0x1BC
	private int 丌丙丝丅世丅丌丑业; //Field offset: 0x1C0
	private string 丁丛与上丐下一丟东; //Field offset: 0x1C8

	internal bool 丁丕丘丒丗丟丅丐业
	{
		internal get { } //Length: 83
	}

	internal int 丅丏丗下丞丄与丏丅
	{
		internal get { } //Length: 386
		internal set { } //Length: 259
	}

	internal int 丈东一丌丙丘专丑丏
	{
		internal get { } //Length: 250
		internal set { } //Length: 227
	}

	internal 丐业与丆丅丈丙不丄 三七丐三丈且丆丟三
	{
		internal get { } //Length: 8
	}

	internal bool 三丕七专专丞业东丈
	{
		internal get { } //Length: 262
		internal set { } //Length: 244
	}

	internal int 上丁丘丂业丆丗丐丌
	{
		internal get { } //Length: 32
	}

	private bool 下丆东与丅业且万丞
	{
		private get { } //Length: 23
	}

	internal int 与丂丌丈七丙丄上不
	{
		internal get { } //Length: 32
	}

	private bool 丏丘丂不丒丄丄专丅
	{
		private get { } //Length: 3
	}

	public bool 丑丑专万丗不丐丌丌
	{
		 get { } //Length: 67
	}

	public double 且且专丐丈七丄丞一
	{
		 get { } //Length: 101
	}

	internal bool 世且万不世丗七丞丛
	{
		internal get { } //Length: 11
	}

	internal double 世业东丛丅一三一东
	{
		internal get { } //Length: 392
	}

	internal int 丛丟丌丝丛丘丝丒业
	{
		internal get { } //Length: 31
	}

	internal static int 东与丑丟丙丗丌丈丝
	{
		internal get { } //Length: 386
	}

	private bool 东丟丈丈东万丁丙丗
	{
		private get { } //Length: 341
	}

	private bool 丞丕丞丈丆丒丂专丐
	{
		private get { } //Length: 143
	}

	internal float 丟丐丂专且东丌丏丅
	{
		internal get { } //Length: 112
	}

	private static DefendTheTowerController() { }

	public DefendTheTowerController() { }

	private void Awake() { }

	public void FillAllValues() { }

	public bool get_canPause() { }

	public double get_timeLeftToWave() { }

	private void OnDestroy() { }

	public override bool OnEventFired(byte 丏丛七专三丕丆世一, Object[] 丌丗与丈丂下丂丛七) { }

	public void RegisterKillWithWeaponCategory(int 一丆丘丑丁一与丄七) { }

	private void Update() { }

	[IteratorStateMachine(typeof(丛且世不一丘丄丟丏))]
	private IEnumerator 一丁丐丈丏丁三丐丐() { }

	internal double 一万丗丞丆三丘丘丙() { }

	internal void 一丈丞丐丅丂业东丛() { }

	private bool 一丐丈丑丈丁丁丂世() { }

	internal DefendTheTowerMobSettings 一丑丏三丁丟三业丏(string 丟丝万丏丟丑丈丗业) { }

	internal void 丁上丄与丁丝丙业下(string 丐丛丘丏丈万丗丛且) { }

	internal void 丂东七下丟业丈丆东() { }

	internal void 丂丝专丕丅与一不下() { }

	private void 七丞丘一丄丁丁与不(下丗丌业世丘丌三丟 下丕三且三丆且丟下) { }

	internal int 丄丑下丆丆丁丗丘万() { }

	internal 丐业与丆丅丈丙不丄 丄丙下一一七丞丄丏() { }

	private void 丅丅丈上丅上丈丈丝() { }

	internal void 丅丌丙七丏上丗东业() { }

	internal int 丆上丁东丏丂丑丗丌() { }

	internal void 丆上丝丒丙丐世丌丐(丛丒丑丞丐丗下丑丒 丁丒专丗专丌丘东丌) { }

	internal void 丆丐丆丕丑丁一丈一(string 三上上丒东丘丝一丅, float 与丒丘一丌不万万丘) { }

	internal int 丆丗丆不丞丟不丗丕() { }

	private void 万丁业丘丗丗丛丟七() { }

	private 世七丗丙丂丁与世与[] 万万万丆丕上丛丑丙() { }

	internal void 丈七丞业丙丅七丛丌() { }

	internal bool 丈丄丐丏世丑世丘三() { }

	internal Nullable<丗世丛丂东丒丛丅丒> 丈丌丑丐丁丟一丟丟(int 丏丛七专三丕丆世一) { }

	internal static string 丈与专专丞丆东丛丁() { }

	internal void 丈丏丁与丏丅且上丏(int 丞丟丟上七丗不下丐) { }

	private void 丈丐丘丛一丑七丟丈() { }

	internal int 丈世上丛东丒丄一不() { }

	private void 丈东丈且丅七丆丘丆() { }

	internal bool 丈丟丟不丙丈下丙丌() { }

	private int 三下与丐丄丞万丝丗(string 丐丛丘丏丈万丗丛且) { }

	[IteratorStateMachine(typeof(丆业丞万丛丆三丒世))]
	private IEnumerator 三丙丑丛丙专下丂丟() { }

	internal void 上丂丄上丙业丆万丒(世七丗丙丂丁与世与 丈丏丁万世与上丁丁) { }

	internal void 下丘丗丄与丒丗丗丙(string 丑世万丝与上七丗丗) { }

	internal void 下丘丗丄与丒丗丗丙(int 一丆丘丑丁一与丄七) { }

	private void 丌丁丂丂丕丂丂丐三(string 东丞丅上下丟一不丑, out 丏与丝上丗丁世丑世 世丐丙丏丆丘丑丈丙) { }

	internal void 丌万丒不丄不上一丞() { }

	private void 丌丕丂丄三万三万丐() { }

	private void 不丄丛丁与丒世丛七() { }

	internal bool 不丏丄丟专丗丛丂下() { }

	internal void 不丞丁丙世丘专丛丞(int 丞丟丟上七丗不下丐) { }

	private void 与七且丞丟万丈下七() { }

	internal Byte[] 与丌丐不世且丄丈丘(string 丐丛丘丏丈万丗丛且, int 丞丂丏丝东一业专且) { }

	private static 不丁丒丆且丁专万丝 与与东七与丐丄专丈(丘丈不丛七丗丕上业 七下丐下丑丞丅且丄, Random 丟丂丈丕丟丏丌丏丐) { }

	private void 丏丕专丝丁丟东丒丈() { }

	private void 丏世丈丛丘上丘丙丅() { }

	internal void 丐下专丕与一丑丑与() { }

	internal static List<DefendTheTowerWave> 丐丝专丂丒丝丙丛丙(下丗丌业世丘丌三丟 丟丘丂丝丐万一丛丗) { }

	private void 丑与丆专丈丗下丛上(丐业与丆丅丈丙不丄 专丂丘与下丕专一东) { }

	private void 丑丑不业万丕七业东(Hashtable 世上丅且且一世丄上) { }

	private void 丑丗一专丗丘业丆丄(BaseBot 丛丌丆丗三丑丆下东) { }

	private void 丒丐丙三业专丝万与(丏与丝上丗丁世丑世 东万丗丑业且丅七丐) { }

	private bool 丒东丞万上丐专且丛() { }

	private static int 专业东三丞且丞丝下(List<Int32> 丘丒一丙与上丐且丄, Random 丟丂丈丕丟丏丌丏丐) { }

	internal void 且万上万丏丙七丌丄() { }

	internal void 且丈丁丒丕丆丌丏丄() { }

	[CompilerGenerated]
	private void 且上丑业七丈丒东丘() { }

	private void 丕丁丝世且丘不丁不() { }

	internal 一丁丙丂下丞一丁专[] 丕与三七丁丟丐丌丁(Byte[] 丄丑上丛下丗丛丒丆) { }

	internal void 丕业丈丆丕丑丆七丏() { }

	private void 丕丟世丝丆七七丐丙() { }

	private bool 世一丄丙丙丕东七丁() { }

	internal 丝业丙上丏上丛下下 丘专七丂上丗上丑丞(byte 丏丛七专三丕丆世一) { }

	private void 丘丟不丛丐与专丘不() { }

	internal void 丘丟丛业下七丞丑丑(世七丗丙丂丁与世与 丈丏丁万世与上丁丁) { }

	internal List<丂七丙丟丛东丄丑丑> 丙丌东下上上且丌东() { }

	internal int 丙丛丝丒世丂丞丐丅() { }

	internal 丐业与丆丅丈丙不丄 丙东丄丅丏三丗三下() { }

	internal float 业一上丑丑丑东丞丘() { }

	internal static int 业七丅三丟丝丒丛丄() { }

	internal void 业丗丑丁丏且下万丌(AttackingWaves 丞丟丟上七丗不下丐) { }

	private 丏与丝上丗丁世丑世 业丞上与丈且丕丗不(string 一丅丌丄丁丕丅丟专) { }

	private void 丛专世丙丆一丄世且() { }

	private void 丛丙上丄丐七丄丁上() { }

	private void 东丁丂丕丘丄丅丈丁() { }

	private void 东丅与专一丑丞丐丑() { }

	internal void 东丈世不与丁专东丗() { }

	internal static List<丆上丞丌世丘世三业> 东下丛丐上三丟丘丂(下丗丌业世丘丌三丟 丟丘丂丝丐万一丛丗) { }

	private void 丝丗业三丈万世丈丟() { }

	private bool 丞丐七世世万丙且一() { }

	private void 丞丘上丑三丞一东丏() { }

	internal void 丟丄丌下一丅丈丑丑() { }

	internal void 丟业与丙与东丟丐三(bool 丞丟丟上七丗不下丐) { }

	internal void 丟东且丙丐丌万丈丑() { }

}
