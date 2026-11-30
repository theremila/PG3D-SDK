//Type is in global namespace

internal class Portal : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class 不丕丂丅万丁丆下与 : IEnumerator<Object>, IEnumerator, IDisposable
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
		public 不丕丂丅万丁丆下与(int <>1__state) { }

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
	private sealed class 丘专丌丗丏丘丘万丝 : IEnumerator<Object>, IEnumerator, IDisposable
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
		public 丘专丌丗丏丘丘万丝(int <>1__state) { }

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
	internal bool 东丂下丁丕丆丄一丒; //Field offset: 0x60
	private Coroutine 丄丄丅丄世世下丆世; //Field offset: 0x68
	private Coroutine 业三丕丐东丂丈丙万; //Field offset: 0x70
	private bool 丑丆丆丅丒下丗丆丅; //Field offset: 0x78
	private float 丏丟丁丄丄丒丝七三; //Field offset: 0x7C
	private bool 丝丅不丕丅丂丅世业; //Field offset: 0x80
	private int 专丛一丅丌一业丈七; //Field offset: 0x84
	private float 业不丕东丛丟丑且一; //Field offset: 0x88
	private float 丝丂丅丝丟东丁丕丕; //Field offset: 0x8C
	private Player_move_c 丘不不上丝丘丛世不; //Field offset: 0x90
	private float 不七丗不东不丘不丐; //Field offset: 0x98
	private 且业丏与七丘东丝丞 丕丟东丈一丞丅丆业; //Field offset: 0x9C
	private 丞丗丄丛七丘世世丕 丌东三丁丟丏丙下丙; //Field offset: 0xA0
	private int 丑丟专不世丗丛丞不; //Field offset: 0xA4
	private string 东丅丈丏下丟东丙丏; //Field offset: 0xA8
	private bool 丕上丄丟丁七东丏丒; //Field offset: 0xB0
	private Vector3 下丂丗丂与丑下不丗; //Field offset: 0xB4
	private bool 丘丂专丌丏与七下丘; //Field offset: 0xC0
	private float 丞丐丞丕丙丟丐专丛; //Field offset: 0xC4

	internal static int 东丟丝丙一丑丌丁业
	{
		internal get { } //Length: 186
	}

	internal static int 丝丈丞丝丆不三丑丄
	{
		internal get { } //Length: 142
	}

	public Portal() { }

	private void Awake() { }

	public void DeactivateEnemyPortal() { }

	public void DeactivatePortal() { }

	private void OnDestroy() { }

	private void OnTriggerEnter(Collider 东丙丘丘万七且专丗) { }

	public void SetEnemyPortal(Vector3 三三丟丝丕丝上丕专, Quaternion 丞与丘丈丈丗丌丟丑, bool 世七丗且丕丑丞丐不 = false) { }

	public void SetPortal(Vector3 三三丟丝丕丝上丕专, Vector3 丌丘七丞丐丝丟丛世, out Quaternion 丝世丘丟丁与丞丏上, Gradient 丏丂丕七不丛丅上丙, Rocket 丕且丕丞丝上丙丘丅) { }

	private void Update() { }

	private void 丄丆专东丙丗专且丙(Gradient 丏丂丕七不丛丅上丙) { }

	private void 丈专丅丂丆且下丈丟(Player_move_c 丂丒丁丂丕丈丑丞丝, int 丈丐丐丕业丗万丘丆, float 丆与一丆丗丂七丙万, float 丐丒丑与丗七世丗丂, float 丝丗下丄不一丗丐丏, 且业丏与七丘东丝丞 丙七丘专上丑丄丆丌, 丞丗丄丛七丘世世丕 一丟丙丂丂丈丁丑丙, int 七丏丂丙上丐业专丄, string 丄万上丆与丘且一丆) { }

	[IteratorStateMachine(typeof(不丕丂丅万丁丆下与))]
	private IEnumerator 下丙业丁且丗且丛丂(bool 一且东且七且丐七丄) { }

	internal static int 丌一不不丗丞丌万业() { }

	[IteratorStateMachine(typeof(丘专丌丗丏丘丘万丝))]
	private IEnumerator 丌丁上丝丈丆万世上() { }

	internal static int 不三专丅丏丈丘万且() { }

	private void 且丅丂丌丈万七业丏() { }

	private float 东丂东丗丟丝丈与专(bool 丄上丏三万东三与世, 东与一丈丄丅丒丟丁 下丑丞丛丛丏世丐丆) { }

	private float 丟丄丙且丕上丞且三(Vector3 丝不丗丙丏丌万丌丂, bool 丁七丟七丈丑丆丞丗 = false) { }

}
