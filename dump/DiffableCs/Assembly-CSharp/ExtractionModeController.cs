//Type is in global namespace

internal sealed class ExtractionModeController : OnlineModeController
{
	[CompilerGenerated]
	private sealed class 丌丐丅丕东丙下丟且
	{
		public string mobName; //Field offset: 0x10

		public 丌丐丅丕东丙下丟且() { }

		internal bool 丈丙丈丘丄与丕丘丂(ExtractionMonster mb) { }

	}

	[CompilerGenerated]
	private sealed class 丕丄万上丝丞上专丗 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public float timeOut; //Field offset: 0x20
		public ExtractionModeController <>4__this; //Field offset: 0x28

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
		public 丕丄万上丝丞上专丗(int <>1__state) { }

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
	private sealed class 丛丗丒丘三丄上丟世
	{
		public string name; //Field offset: 0x10

		public 丛丗丒丘三丄上丟世() { }

		internal bool 业与丗丕丛丂丈丑下(ExtractionMonster mb) { }

	}

	[CompilerGenerated]
	private sealed class 丞东丟丅丗丒丛不丌 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public ExtractionModeController <>4__this; //Field offset: 0x20
		public float startTimeOut; //Field offset: 0x28
		private PlayerSpawnPoint <point>5__2; //Field offset: 0x30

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
		public 丞东丟丅丗丒丛不丌(int <>1__state) { }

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

	private const float 丐丏业丂丁丑丅与丅; //Field offset: 0x0
	private const float 丕不丘业丑丞与丑万; //Field offset: 0x0
	private const float 三不丄丗上且丝万丁; //Field offset: 0x0
	private const float 与丌一业丏下丅不丏; //Field offset: 0x0
	[SerializeField]
	private AudioSourcesManager audioManager; //Field offset: 0x320
	[SerializeField]
	internal AudioClip portaliumPickUpSound; //Field offset: 0x328
	public ModeStartCondition startCondition; //Field offset: 0x330
	private 东万丈丟丁丑东业丄 丗丐万丗不专丈万丗; //Field offset: 0x338
	private string 东丑三丐丆丅丒丏且; //Field offset: 0x340
	private string 丐丆丂世丄丘下丁丞; //Field offset: 0x348
	private string 一丌丒下七丙且丘七; //Field offset: 0x350
	private byte 世东丟三东丕丝三丈; //Field offset: 0x358
	private byte 丙专万万丕丟丟一不; //Field offset: 0x359
	private bool 丌丟丆丑东业丟丕万; //Field offset: 0x35A
	private bool 丒丆东七丙丕丘丑丌; //Field offset: 0x35B
	internal List<丑万丌丟七丙丈丕万> 上下东三丄丈下丂丆; //Field offset: 0x360
	private 一丌丁七丏一万丆丏 丗上丕丈丈业丏业丐; //Field offset: 0x368
	[CompilerGenerated]
	private bool <七业专丐丂东丒丂一>k__BackingField; //Field offset: 0x370
	[CompilerGenerated]
	private bool <丈丘丈丒丆丐三丅丕>k__BackingField; //Field offset: 0x371
	[CompilerGenerated]
	private float <丒七丐业丙专丝一丂>k__BackingField; //Field offset: 0x374
	[CompilerGenerated]
	private float <一丌且七上三丝不丝>k__BackingField; //Field offset: 0x378
	[CompilerGenerated]
	private float <东丕专丗七丑丈上丑>k__BackingField; //Field offset: 0x37C
	private 专业丞丛一丁丞丑丙 丞业七万一丞丂上丝; //Field offset: 0x380
	private 丌业丐三丒丕万丗专 丁与丙七世丕丟一上; //Field offset: 0x388
	private float 丈丘东丗丛丐一不丟; //Field offset: 0x390
	[SerializeField]
	[Tooltip("Расстояние на котором работает индикация шагов")]
	private float _stepsDetection; //Field offset: 0x394
	[SerializeField]
	[Tooltip("Расстояние на котором работает индикация выстрелов")]
	private float _shotsDetection; //Field offset: 0x398
	[SerializeField]
	[Tooltip("Задержка секунд перед стартом игрока для показа камеры уровня")]
	private float _startTimeOut; //Field offset: 0x39C
	internal int 丐丕丄丙丑丏世丟丄; //Field offset: 0x3A0
	internal int 下专丈丒下丈丌丙且; //Field offset: 0x3A4
	internal int 丐世丘丆不丏丘三丏; //Field offset: 0x3A8
	internal int 下丒丕丈东丛丐丈丞; //Field offset: 0x3AC
	internal List<Int32> 专三丘丟七丝丌下丘; //Field offset: 0x3B0
	internal int 丆三丏三三丘丌丌丙; //Field offset: 0x3B8
	internal 万丕专丏三丞丌丐丐 与丒一丑且丟丏不东; //Field offset: 0x3C0
	internal List<ExtractionMonster> 不东一丗丗丙专专丛; //Field offset: 0x3C8
	internal DateTime 丘丅丈业丒丛丙丒丕; //Field offset: 0x3D0
	internal DateTime 丝丞上丟丅丁丄上丛; //Field offset: 0x3D8
	internal string 丝与丕东丏丞三丗丝; //Field offset: 0x3E0
	internal string 丝丞丆丄丑专下不上; //Field offset: 0x3E8
	internal bool 丄丌万一专丁丆丕丄; //Field offset: 0x3F0
	internal List<下丘下业丛丝丅且丏> 与丝丄七丟丑下丅丒; //Field offset: 0x3F8
	internal Dictionary<String, 丟一丌业丒三东七业> 下专丒丅与且丈丅丈; //Field offset: 0x400
	internal int 丝与万丟丆丝丗丞丝; //Field offset: 0x408
	internal Dictionary<Int32, ExtractionWeaponSettings> 丘万世一丁丂东丄上; //Field offset: 0x410
	internal Dictionary<Int32, MultiplicatorPointSettings> 上丈丞与世丆且业丅; //Field offset: 0x418
	internal int 专与丌七一丅业下丑; //Field offset: 0x420
	internal double 丂丛一三丄不三专丌; //Field offset: 0x428
	internal double 一丌丈专不世丟丁丈; //Field offset: 0x430
	internal int 丈丐丟上丆与丒一丁; //Field offset: 0x438
	internal int 丙且与丑丘且丟丐丛; //Field offset: 0x43C
	[CompilerGenerated]
	private float <丙世一丅一丝丐丒丄>k__BackingField; //Field offset: 0x440
	[CompilerGenerated]
	private bool <丛七丙万三丝丐丒下>k__BackingField; //Field offset: 0x444
	private int 下丄三丑且东七丈丒; //Field offset: 0x448
	private bool 下下世丈丝丁丂丘不; //Field offset: 0x44C
	internal int 丈东一丌丙丘专丑丏; //Field offset: 0x450
	public string shopEquipedArmor; //Field offset: 0x458
	private int 万三世与丏丘丆专丘; //Field offset: 0x460
	internal bool 七丘丄丁丈丁丞丐丐; //Field offset: 0x464

	internal float 丂下与七丄丐七下丈
	{
		[CompilerGenerated]
		internal get { } //Length: 9
		[CompilerGenerated]
		private set { } //Length: 9
	}

	internal float 丂与三一专丟丏七世
	{
		[CompilerGenerated]
		internal get { } //Length: 9
		[CompilerGenerated]
		private set { } //Length: 9
	}

	internal int 丄三丗世不与丒丒世
	{
		internal get { } //Length: 162
	}

	internal float 丄丏万东丅丛世世丛
	{
		[CompilerGenerated]
		internal get { } //Length: 9
		[CompilerGenerated]
		private set { } //Length: 9
	}

	public int 三一丛丌丞丐丝丐业
	{
		 get { } //Length: 369
	}

	private bool 三上东丞下东且丗丞
	{
		private get { } //Length: 193
	}

	internal bool 三丕七专专丞业东丈
	{
		internal get { } //Length: 11
		internal set { } //Length: 28
	}

	internal bool 三丙丆丈丘丛丒一业
	{
		internal get { } //Length: 25
	}

	internal double 不丂万丏万不丄三业
	{
		internal get { } //Length: 43
	}

	internal float 不丛丘丑丛三丌下丝
	{
		[CompilerGenerated]
		internal get { } //Length: 9
		[CompilerGenerated]
		private set { } //Length: 9
	}

	private 丌业丐三丒丕万丗专 与丛丛且且丙丗丌丅
	{
		private get { } //Length: 146
	}

	public static string 丐下万丙丑丙世丅丙
	{
		 get { } //Length: 455
	}

	internal bool 专专七丏三专丗与丟
	{
		[CompilerGenerated]
		internal get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 7
	}

	public 一丌丁七丏一万丆丏 专丘丘万三且世丙一
	{
		 get { } //Length: 136
	}

	internal float 专业丁不丂丌丛丙丏
	{
		internal get { } //Length: 9
	}

	internal float 丗丛丏丙丈丏丌上不
	{
		internal get { } //Length: 9
	}

	internal bool 且世且丐丌丄丌丅丒
	{
		internal get { } //Length: 31
	}

	internal bool 且丞丌丗世业东七丞
	{
		internal get { } //Length: 31
	}

	internal bool 世且万不世丗七丞丛
	{
		internal get { } //Length: 19
	}

	internal double 丛丙丁丅丘丟与丆丞
	{
		internal get { } //Length: 65
	}

	internal int 东七上丒丗业丏丏丕
	{
		internal get { } //Length: 250
		internal set { } //Length: 227
	}

	internal virtual bool 丝不丝世东丒且丝丆
	{
		internal get { } //Length: 3
	}

	internal bool 丝丗下丅丌丂世一丟
	{
		[CompilerGenerated]
		internal get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 7
	}

	internal bool 丞万丐七一丒世业丘
	{
		[CompilerGenerated]
		internal get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 7
	}

	internal float 丞下丙丈三与万丒丑
	{
		internal get { } //Length: 72
	}

	public ExtractionModeController() { }

	private void Awake() { }

	protected virtual void Destroy() { }

	public static string get_EquipedArmor() { }

	public int get_scoreForWanted() { }

	public 一丌丁七丏一万丆丏 get_shop() { }

	public virtual void Initialize() { }

	public virtual void LocalEndMode(BaseConditionEndRound 丏一丁丆丗丁丝与丈) { }

	public virtual void OnDisconnect() { }

	private void OnMasterClientSwitched(丆与丘万丌丒丒丌丁 丟专丛丝丟丛世丆丄) { }

	[CompilerGenerated]
	internal bool 一万丙丏丏丁丒丒丝() { }

	protected virtual 业丒丐且不丏且一万 一丑丅与不世一丘丞(丁七丁丌丛丒丛丑丒 丐丈丗丗丟丟三丅丌) { }

	internal virtual bool 一专七不丆丗丒丈丅() { }

	[CompilerGenerated]
	private void 丁专丌丝且丗丂丒丙(float 丞丟丟上七丗不下丐) { }

	internal bool 丁东丟丆丘丐七丙万() { }

	internal float 丂丁丟丈丐丄丆丙丁() { }

	private bool 七丈世一上丒丙与丑() { }

	internal virtual void 七专丈丕丘丞丄下与(AudioSourseOnOff 与七万丘且上丅丘丌) { }

	private void 丄丒丅丏丙东丝三丒() { }

	private void 丅丄下一丘丏丆下丑() { }

	internal void 丅丌上丑三七七丂丐(int 丞丟丟上七丗不下丐) { }

	protected virtual void 丅丘丑丙丐丌七丄且(Hashtable 世上丅且且一世丄上) { }

	private void 丆丏不不丐万七丌与(NetworkStartTable 上不丝三丟丟上丟业) { }

	private void 万丂丟丗丒丌丏上丝(bool 专丞丈丙与下丄丞丘 = false) { }

	private void 万丟丐丐丈七丐丆七() { }

	internal double 丈丁丒丏七七丕丞丛() { }

	internal bool 丈丄丐丏世丑世丘三() { }

	private void 丈丐丘丛一丑七丟丈() { }

	private void 丈丙与上丄上丒丁丙() { }

	private void 丈东丄上七七丐三丝(bool 万丁丝丝丄且丆不业 = false) { }

	internal bool 丈丟丟不丙丈下丙丌() { }

	internal virtual void 三丄丐下丑丒三业丂() { }

	internal void 三万专万丒丗一丙且() { }

	internal int 三下与丐丄丞万丝丗(string 丐丛丘丏丈万丗丛且) { }

	[CompilerGenerated]
	private void 上丅丌丝丝丆丏三丕(bool 丞丟丟上七丗不下丐) { }

	private void 上丒丙丘丒丅丏专万() { }

	private void 上且丒丘且七下不专() { }

	internal void 上丘与丕丕丗业业七() { }

	[CompilerGenerated]
	internal float 上丝丏丙上丝万丏专() { }

	internal double 下万丑丙专丙丐丞丅() { }

	internal bool 下丙专丘丄丐丒不丑() { }

	[CompilerGenerated]
	private void 丌且丆与丌上万世丏(bool 丞丟丟上七丗不下丐) { }

	[IteratorStateMachine(typeof(丞东丟丅丗丒丛不丌))]
	private IEnumerator 丌世丙上丒丞丞丄一(float 上丅一丁世丟不丗丐 = 2) { }

	private void 丌丛三东丟丅丈东专() { }

	private void 不一不与丌丞丗不专(bool 万丁丝丝丄且丆不业 = false) { }

	[CompilerGenerated]
	internal bool 不丆丏下丁业丕丗丛() { }

	protected virtual void 不丏丐业丄丈专丏丌(bool 万丁丝丝丄且丆不业) { }

	private void 与三丅世东与丟丗丒() { }

	private void 与丛下丅丌丁丛丅不() { }

	internal void 丏不专丏丑世业上三(NetworkStartTable 上不丝三丟丟上丟业) { }

	private 丌业丐三丒丕万丗专 丐万丂七丞丌专一下() { }

	private void 丐不丑丏丅一东三下(bool 万丁丝丝丄且丆不业 = false) { }

	[CompilerGenerated]
	private void 丑七丈万丐丝丟丙七(float 丞丟丟上七丗不下丐) { }

	internal virtual bool 丑丘丑丂三业且丄下() { }

	protected virtual void 丑丙且丏丐丘丟三七() { }

	internal int 丒上丁与与丏丌丑业() { }

	internal float 丗上七丒专丂丗世丞() { }

	internal float 且万丂丏丒丆万丙丆() { }

	internal virtual bool 且三万丗东丑丄丙丆(AudioSourseOnOff 与七万丘且上丅丘丌) { }

	[CompilerGenerated]
	private void 且不丆丕三丙专丛丒(bool 丞丟丟上七丗不下丐) { }

	private void 且不东且丛丙丄丐与() { }

	[CompilerGenerated]
	internal bool 且丐丞丘丘丐丒不丂() { }

	internal bool 且且与一与丒七与下() { }

	[CompilerGenerated]
	internal float 丕丑丑东专丅丏三丄() { }

	private void 世丑丟七丑丄丑且丈() { }

	internal float 世丟且丒丆专丈丒丌() { }

	[IteratorStateMachine(typeof(丕丄万上丝丞上专丗))]
	private IEnumerator 丘且丕世丏丙与一丁(float 与与丏丟不丞专丁专) { }

	internal bool 丙丄丏丕且丄丏丛丌() { }

	[CompilerGenerated]
	private void 丙丈丟业丒丗一丛丄(float 丞丟丟上七丗不下丐) { }

	internal PlayerSpawnPoint 丙丐不丂丒丒世丑丅() { }

	private void 业丈丌丅与三丈丌丂(bool 万丁丝丝丄且丆不业 = false) { }

	[CompilerGenerated]
	internal float 业三专丅东丄丄专丅() { }

	private void 业丙丄且丞上世业三() { }

	internal int 东丌丌丞丒丙下东世() { }

	internal static int 丝业丕丕不丗丒且上(int 丆丂丂七与丂专丈专) { }

	internal ExtractionMonster 丞一一丌丗丛一丑三(string 丐下丄丆丏世丁一一) { }

	[CompilerGenerated]
	private void 丞丅丛业三丗丑上丛(float 丞丟丟上七丗不下丐) { }

	[CompilerGenerated]
	internal float 丞丑丁丂丅上三专丐() { }

	private void 丟一世丕丈丏丒丟与() { }

	private void 丟丄丌一丆上丘七丅() { }

	internal void 丟业与丙与东丟丐三(bool 丞丟丟上七丗不下丐) { }

}
