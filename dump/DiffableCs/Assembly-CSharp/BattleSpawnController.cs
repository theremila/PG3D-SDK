//Type is in global namespace

internal sealed class BattleSpawnController : PGBehaviour
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Comparison<PlayerSpawnPoint> <>9__27_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal int 丆丒丙上东业七专丁(PlayerSpawnPoint pointA, PlayerSpawnPoint pointB) { }

	}

	[CompilerGenerated]
	private sealed class 丝丛不上丕与与丆下 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public Queue<Vector3> positionsQueue; //Field offset: 0x20
		public Vector3 position; //Field offset: 0x28
		public BattleSpawnController <>4__this; //Field offset: 0x38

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
		public 丝丛不上丕与与丆下(int <>1__state) { }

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

	internal static BattleSpawnController 丒丘丆丒丟丕万东东; //Field offset: 0x0
	private const float 丝丁丌丆不丌丐丏丈; //Field offset: 0x0
	[SerializeField]
	private float enemyMinDistance; //Field offset: 0x50
	[SerializeField]
	private float allyMinDistance; //Field offset: 0x54
	private float 丝上世丑丐丌丟三与; //Field offset: 0x58
	private float 专与下七丑丄三七与; //Field offset: 0x5C
	private float 丟专丟丁丏世丒丏不; //Field offset: 0x60
	private float 七丑丙丗上丞七丈丐; //Field offset: 0x64
	private readonly Queue<Vector3> 丙丐业不丗下不万下; //Field offset: 0x68
	private readonly Queue<Vector3> 一万与世丅世一专丝; //Field offset: 0x70
	private Boolean[] 丑丕与丝丒丂不丆丟; //Field offset: 0x78
	private Boolean[] 一上丑与上三万丟丒; //Field offset: 0x80
	private List<PlayerSpawnPoint> 世丗丌一丒丁丅丅丕; //Field offset: 0x88
	private List<PlayerSpawnPoint> 丈丌三上丑且上丅丂; //Field offset: 0x90

	public BattleSpawnController() { }

	private void Awake() { }

	private void Start() { }

	internal void 丂上上专丑与丝上丌(Vector3 三三丟丝丕丝上丕专, int 丙与下丂且丟一世专) { }

	private void 丂丙丄一业下下丒下(List<PlayerSpawnPoint> 东丛丑业与东丙丁世, List<PlayerSpawnPoint> 丒三与丗专丙专丟七) { }

	[IteratorStateMachine(typeof(丝丛不上丕与与丆下))]
	private IEnumerator 丅丒丌世丝与丞丕丅(Queue<Vector3> 丒丙万与丛丟下丙七, Vector3 三三丟丝丕丝上丕专) { }

	internal void 三丅世丕丌丘丈丄三() { }

	private List<PlayerSpawnPoint> 上不丟世丏一丐丁丟(List<PlayerSpawnPoint>[] 东丙专丄专世丁专丈, bool 东专不且下丁七丕七, float 丛丙丘丗丄上下丘万 = 1) { }

	private void 丑丂丄丂七丟丑业业(List<PlayerSpawnPoint> 东丛丑业与东丙丁世, List<PlayerSpawnPoint> 丒三与丗专丙专丟七, List<PlayerSpawnPoint> 业业丞万上丐丆专且, List<PlayerSpawnPoint> 丂丕丁丈七一丏丗世) { }

	private void 丒丟丒与下丒世业世(丆与丘万丌丒丒丌丁 丝丆丈丌丟丄丑下丌, int 丌业丄丅丑丘丙三丛) { }

	private bool 且与东一丘东丄世丝(Vector3 丟不丐三且丒且丙丕, Vector3 丌且世丁专丂丝一丞, float 丗丙丕业万丒丂世不) { }

	internal PlayerSpawnPoint 丘丏专东丕丁丏丛丞(丁丑丐丘丝丁丕丌与 不丑与丑一丆专丌丅, 丅丛七丑七丟丏专与 七下丗丞且万上业三) { }

	internal PlayerSpawnPoint 丘业万丒丟丞万丟丈(int 七丘丏不丈且与业一, int 七丞丐东丒丑七丅丕) { }

	internal PlayerSpawnPoint 丙丐不丂丒丒世丑丅(int 三三丕一不一丑丗丟, int 七丘丏不丈且与业一, 丁丑丐丘丝丁丕丌与 不丑与丑一丆专丌丅, 丅丛七丑七丟丏专与 七下丗丞且万上业三) { }

	private void 业三丞下业丒丛丘世() { }

	private List<PlayerSpawnPoint>[] 业业丂丅专丈丄下世(丁丑丐丘丝丁丕丌与 不丑与丑一丆专丌丅, 丅丛七丑七丟丏专与 七下丗丞且万上业三) { }

	private bool 丛丟丄丛丅丑上万丆(PlayerSpawnPoint 下且丞东丂丗业下丁, float 丛丁东丅丞丘丈丆丁, bool 丆业丝业丙丏丁丂丐, float 业三东丛且丄丞丌丆, float 丗世丕上丄丞丏丙七) { }

	private int 丝丕与丆丏丗丆丛丐() { }

	private List<PlayerSpawnPoint> 丝丙丙不丌上丈丙世(List<PlayerSpawnPoint> 且且丁万不丂丂丐下, float 丞丒专不丈七丞与丝) { }

	private List<PlayerSpawnPoint>[] 丞丄世丂丐七丛一丞(丅丛七丑七丟丏专与 七下丗丞且万上业三) { }

}
