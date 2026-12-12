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

		internal int 丒专丗丌丙七丈丈丛(PlayerSpawnPoint pointA, PlayerSpawnPoint pointB) { }

	}

	[CompilerGenerated]
	private sealed class 丟丌丈丂万丟丌世丌 : IEnumerator<Object>, IEnumerator, IDisposable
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
		public 丟丌丈丂万丟丌世丌(int <>1__state) { }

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

	internal static BattleSpawnController 丑一三丏不丞上丅万; //Field offset: 0x0
	private const float 丞丂一业专丁丛丒业; //Field offset: 0x0
	[SerializeField]
	private float enemyMinDistance; //Field offset: 0x50
	[SerializeField]
	private float allyMinDistance; //Field offset: 0x54
	private float 业与丂丆丐丁丂专丐; //Field offset: 0x58
	private float 业丗丏三丝丑丝丕与; //Field offset: 0x5C
	private float 丄丘丟七丆万下丈一; //Field offset: 0x60
	private float 丙丟丅丝丒丟丞丑丏; //Field offset: 0x64
	private readonly Queue<Vector3> 专丑丐万丈世丛一丗; //Field offset: 0x68
	private readonly Queue<Vector3> 业一丟丑丙且丒丕万; //Field offset: 0x70
	private Boolean[] 一丁丁丒丁丁东万丝; //Field offset: 0x78
	private Boolean[] 丕专世上业丝丝丂东; //Field offset: 0x80
	private List<PlayerSpawnPoint> 七丆专与业丈丝丘上; //Field offset: 0x88
	private List<PlayerSpawnPoint> 丏丝丂丏三丐一东丈; //Field offset: 0x90

	public BattleSpawnController() { }

	private void Awake() { }

	private void Start() { }

	private void 一不丅丁与丙与丒丛() { }

	private List<PlayerSpawnPoint> 七丗丏业世丗万且业(List<PlayerSpawnPoint> 丙丈丙上七七丞丐丕, float 丆世丞世且丁专丘丆) { }

	private int 丄下且三丗东七世世() { }

	private List<PlayerSpawnPoint>[] 丆一专丘丕丟丙丏丈(丗丌丏丏丙三且丒不 下世下丘与丏丈业丅, 丗丝丘丘业丟下丄丟 上世不与下丗丗与丛) { }

	private List<PlayerSpawnPoint>[] 万丄丑丌东万丘丁丝(丗丝丘丘业丟下丄丟 上世不与下丗丗与丛) { }

	internal void 丈万丘丅丑与丞丝上(Vector3 上丁丄东专丅丂丏下, int 丅丑世上丑丂万丆三) { }

	private void 三丑且一上与万专上(List<PlayerSpawnPoint> 丂丙丒不丐不七丄丌, List<PlayerSpawnPoint> 一丐万七三一丆上业, List<PlayerSpawnPoint> 丈与丅丛丘丆丐丟且, List<PlayerSpawnPoint> 丝丙丘下丈丌丑丒上) { }

	private void 上丏丐丂丕东丘丏丌(丐下丏丘三丙上三三 一丐丈世丐世丙丙一, int 上三丐一丙丙上丞丙) { }

	private bool 下与七丞丝丈丟下一(Vector3 上丅丟丂丌东丛下丝, Vector3 丈一丝丑丄专丐丑丗, float 丒丏专丅丞丒不丝丂) { }

	internal PlayerSpawnPoint 下丒上且丌丕丕丌丅(int 丑上丗丄丂东丈丞专, int 丕不丁业丑丐丂丗与) { }

	internal PlayerSpawnPoint 下丘丌且与东丟专丝(int 丄且丈万东专专专下, int 丑上丗丄丂东丈丞专, 丗丌丏丏丙三且丒不 下世下丘与丏丈业丅, 丗丝丘丘业丟下丄丟 上世不与下丗丗与丛) { }

	internal PlayerSpawnPoint 丌与上丛一一世业专(丗丌丏丏丙三且丒不 下世下丘与丏丈业丅, 丗丝丘丘业丟下丄丟 上世不与下丗丗与丛) { }

	private List<PlayerSpawnPoint> 丌且丁丁丘且万丏丛(List<PlayerSpawnPoint>[] 不专丝丐上丑下丏丐, bool 不东上万丙丘丈丝专, float 丟丗不丝丛三三丑不 = 1) { }

	internal void 丏丝丝丅世专业一丁() { }

	private bool 丒丘七专万丙丛丕万(PlayerSpawnPoint 丑丗丗东丏丒丗丛一, float 丟万丏丒且三丁丕丛, bool 丒下丌丝丏丌不丏下, float 万丒东丂与不丟专丛, float 上丆下丐一丑一丕专) { }

	private void 世一七丐丈七上上上(List<PlayerSpawnPoint> 丂丙丒不丐不七丄丌, List<PlayerSpawnPoint> 一丐万七三一丆上业) { }

	[IteratorStateMachine(typeof(丟丌丈丂万丟丌世丌))]
	private IEnumerator 丝业三丟业东丏三丆(Queue<Vector3> 万丅丅专万丁上丁三, Vector3 上丁丄东专丅丂丏下) { }

}
