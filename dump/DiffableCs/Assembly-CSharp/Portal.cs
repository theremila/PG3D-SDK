//Type is in global namespace

internal class Portal : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class 丕丒下丛世丟丒丏丅 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public Portal <>4__this; //Field offset: 0x20
		public bool myPortal; //Field offset: 0x28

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
		public 丕丒下丛世丟丒丏丅(int <>1__state) { }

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
	private sealed class 丝七丌丘一丁三东丌 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public Portal <>4__this; //Field offset: 0x20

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
		public 丝七丌丘一丁三东丌(int <>1__state) { }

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

	public Portal connectedPortal; //Field offset: 0x20
	[SerializeField]
	private Collider triger; //Field offset: 0x28
	[SerializeField]
	private float deactivationTimer; //Field offset: 0x30
	[SerializeField]
	private float delayTeleportation; //Field offset: 0x34
	[SerializeField]
	private Transform outPoint; //Field offset: 0x38
	[SerializeField]
	private ParticleSystem activeVisualization; //Field offset: 0x40
	[SerializeField]
	private ParticleSystem deactiveVisualization; //Field offset: 0x48
	[SerializeField]
	private ParticleSystem enemyVisualization; //Field offset: 0x50
	[SerializeField]
	private string explosionName; //Field offset: 0x58
	internal bool 丅丐丛丛丞丟万丆丕; //Field offset: 0x60
	private Coroutine 不丝东丄丝一丟丑丞; //Field offset: 0x68
	private Coroutine 丗丅丒下丈世丑丟丄; //Field offset: 0x70
	private bool 丕且丞丌丐专三丑下; //Field offset: 0x78
	private float 三与丗与专丐丟三业; //Field offset: 0x7C
	private bool 丌不丏与丛三万丂丏; //Field offset: 0x80
	private int 不专不丙丒丏丙专世; //Field offset: 0x84
	private float 丈下丁丟一丞丅丑七; //Field offset: 0x88
	private float 丛专东丈业丗丌丈专; //Field offset: 0x8C
	private Player_move_c 丞丛不且且一丄丞丗; //Field offset: 0x90
	private float 丂丝业世丝丑丞且世; //Field offset: 0x98
	private 丆七丂不万万丆与下 丈且丌下世与丒丏丑; //Field offset: 0x9C
	private 下业丏丗丅丁丞丁丂 丘丟丗丌丄丁丕丂丒; //Field offset: 0xA0
	private int 丘丆东三丟上东三三; //Field offset: 0xA4
	private string 且丅且万且丏丟下上; //Field offset: 0xA8
	private bool 丛丞丛丒七东七丄丛; //Field offset: 0xB0
	private Vector3 七丏丘丅丁丈丏丒丗; //Field offset: 0xB4
	private bool 丄丄下丄丒丟万万丌; //Field offset: 0xC0
	private float 丙世万丟丞丅上与丂; //Field offset: 0xC4

	internal static int 丂丙专一与东丐丄丆
	{
		internal get { } //Length: 186
	}

	internal static int 丟丌专下丕丏丐下万
	{
		internal get { } //Length: 142
	}

	public Portal() { }

	private void Awake() { }

	public void DeactivateEnemyPortal() { }

	public void DeactivatePortal() { }

	private void OnDestroy() { }

	private void OnTriggerEnter(Collider 丙丁不下下丅东丄三) { }

	public void SetEnemyPortal(Vector3 上丁丄东专丅丂丏下, Quaternion 丆丗世世丟与一丁下, bool 三不万与丁丆丁三丆 = false) { }

	public void SetPortal(Vector3 上丁丄东专丅丂丏下, Vector3 丒丐丈丒丛专丙丘不, out Quaternion 业上丙上丞丘丅下七, Gradient 万丗与东丏丞世丛一, Rocket 丐丒不上东丁丈上丁) { }

	private void Update() { }

	private void 七丘丆丞世丄丗且丐(Player_move_c 上下业三下丂丝丕不, int 一丈丟丝且丏一丅专, float 专丂丒丑丗上下万业, float 丏一上丘一丑业丌东, float 丑丘一东丟丗丒丐不, 丆七丂不万万丆与下 丌丞万与丕东万丁丂, 下业丏丗丅丁丞丁丂 丕与丒七万丛下丕丐, int 丑丒与三丙丑三丂东, string 一丐丅世丑丑丙丞且) { }

	private void 万上世丗丞丗世丄丑() { }

	internal static int 万与丗丌不丑一丞丏() { }

	[IteratorStateMachine(typeof(丕丒下丛世丟丒丏丅))]
	private IEnumerator 上下丁丁业与丘丕丑(bool 一丁丂丑丁丁丑丌丐) { }

	private void 丏丙万丈万丈上下丗(Gradient 万丗与东丏丞世丛一) { }

	private float 丐不专丅丆丗东且丐(Vector3 丌丅与丙丈三丟不三, bool 丁下丂专东丞东丙且 = false) { }

	private float 丕丝万丙丈丘丞丏丈(bool 丆一且三丆丈三万丗, 世一世丝三丅丗东丏 上世业且丁丝且丆丘) { }

	[IteratorStateMachine(typeof(丝七丌丘一丁三东丌))]
	private IEnumerator 丝丗业丐且丐丕丁丑() { }

	internal static int 丞丟丁三下丝丛丗丑() { }

}
