//Type is in global namespace

internal sealed class FortSpawnMob : FortEquipObject, 世一世丝三丅丗东丏
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Predicate<BaseBot> <>9__23_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal bool 下专丙七上丝丂且且(BaseBot x) { }

	}

	[CompilerGenerated]
	private sealed class 丝丈丁与七丞下丘一 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public FortSpawnMob <>4__this; //Field offset: 0x20
		private WaitForSeconds <waitForSeconds>5__2; //Field offset: 0x28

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
		public 丝丈丁与七丞下丘一(int <>1__state) { }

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

	private const string 丄三丆东丐丙上东丁; //Field offset: 0x0
	[SerializeField]
	internal List<String> _spawnBot; //Field offset: 0xD8
	public int maxCountSpawnMob; //Field offset: 0xE0
	public float timeForSpawnMob; //Field offset: 0xE4
	[SerializeField]
	private float _patrolRadius; //Field offset: 0xE8
	private List<BaseBot> 丁下丈丁丛丁丕七丑; //Field offset: 0xF0
	public bool isEnemy; //Field offset: 0xF8
	public GameObject isEnemySprite; //Field offset: 0x100
	public Transform healthBar; //Field offset: 0x108
	public TextMesh nickLabel; //Field offset: 0x110
	private int 且丘丑丗丘东万丘且; //Field offset: 0x118
	private Coroutine 七业丆三不与丌不丙; //Field offset: 0x120
	[SerializeField]
	private Transform _pointSpawn; //Field offset: 0x128
	private string 丄世丌丅下丗丒丌下; //Field offset: 0x130
	[CompilerGenerated]
	private int <丆丙丒丒丌丝丛丘三>k__BackingField; //Field offset: 0x138

	public override Transform 丂专丗丏丁丑丁东下
	{
		 get { } //Length: 35
	}

	public override int 丐丏专专三丂丄且万
	{
		[CompilerGenerated]
		 get { } //Length: 7
		[CompilerGenerated]
		 set { } //Length: 7
	}

	public override bool 业下不业丏丐专丂业
	{
		 get { } //Length: 3
	}

	public override float 丟丂丞业业下丅东不
	{
		 get { } //Length: 7
	}

	public FortSpawnMob() { }

	public override void ApplyDamage(float 丛东丁业丅一东七丐, 世一世丝三丅丗东丏 丌丑丒专且上丙丝丂, Collider 且丁丝丌业丁上业世, Vector3 丙下世丙丘丁丌上与, 丆七丂不万万丆与下 丌丞万与丕东万丁丂, 下业丏丗丅丁丞丁丂 丕与丒七万丛下丕丐 = 0, string 一丐丅世丑丑丙丞且 = "", int 丕丂丗七丟七丌丙七 = 0, 丈丞丑丕丄丟专丐丁 丐专丒七丛丆且丗丗 = null) { }

	private void Awake() { }

	public override bool get_isLivingTarget() { }

	public override float get_maxHealth() { }

	[CompilerGenerated]
	public override int get_moduleResistShownFrame() { }

	public override Transform get_transform() { }

	public float GetGamePlayForBaseGamePlay(int 丅世丝下丐世丘上东, int 丑万专丟专东不业丈) { }

	public override bool IsDead() { }

	public override bool IsEnemyTo(Player_move_c 一丐丈世丐世丙丙一) { }

	private void OnDestroy() { }

	[CompilerGenerated]
	public override void set_moduleResistShownFrame(int 丞丟丙丅下万丒丙七) { }

	private void Start() { }

	private void Update() { }

	private void 丈下一丑三丆丟上一(string 世丅上东东下丒万丟) { }

	internal virtual void 上上与丛专丏丒丆业(byte 三丄丛丛丌丂三丂丏, BaseEquipmentController 丘丘丂世丄万丛丏世) { }

	internal virtual void 丌与丒丑丌丐不丟丁(float 丒三丏下丕丆七丙万, int 且丝下丈丕丁丌丆丙 = 0, 丆七丂不万万丆与下 丁下丗丏丛丄万不下 = 0) { }

	private void 丐丙东丟且丛丘不丒(BotAiController 与丐一丏丌丄业丄一) { }

	private void 丑丝丝丑丂下丈三丟(BotAiController 与丐一丏丌丄业丄一) { }

	internal void 专七丁丄万丒丛三一() { }

	internal bool 专丟丟丛专专丗丛且(string 世丅上东东下丒万丟) { }

	private void 丗东三业丈丘下且丙() { }

	private void 丕丈下丘丆且与丄丏(BotAiController 与丐一丏丌丄业丄一) { }

	private void 世丁丈三一丒丄丂业() { }

	[IteratorStateMachine(typeof(丝丈丁与七丞下丘一))]
	private IEnumerator 丙三丄丑不丅丌丝丞() { }

	private void 丞丛丟与丟丄丘丌与() { }

}
