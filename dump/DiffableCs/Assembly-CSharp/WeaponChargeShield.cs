//Type is in global namespace

internal sealed class WeaponChargeShield : PGBehaviour
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Comparison<RaycastHit> <>9__15_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal int 七下丛丞不上丟万丟(RaycastHit hit, RaycastHit raycastHit) { }

	}

	[CompilerGenerated]
	private sealed class 丅丅丟上不丕专丏丟 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public WeaponChargeShield <>4__this; //Field offset: 0x20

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
		public 丅丅丟上不丕专丏丟(int <>1__state) { }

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

	public Collider shieldCollider; //Field offset: 0x50
	[SerializeField]
	private float protectionAngle; //Field offset: 0x58
	[SerializeField]
	internal float energyDamageMutiplier; //Field offset: 0x5C
	[SerializeField]
	private ParticleSystem protectPartile; //Field offset: 0x60
	[SerializeField]
	private float protectParticleShowTime; //Field offset: 0x68
	[SerializeField]
	private GameObject destroyParticlesObj; //Field offset: 0x70
	private GameObject 丅世丌丒丘下丆与丘; //Field offset: 0x78
	internal WeaponSounds 世世丈下丆丟丆业下; //Field offset: 0x80
	[CompilerGenerated]
	private bool <专上东丂丝丆丟丅丒>k__BackingField; //Field offset: 0x88
	public float speedMultiplier; //Field offset: 0x8C
	private Coroutine 丄三七业且丑丝丝丂; //Field offset: 0x90

	internal bool 丁丏丏丏丕下业丝世
	{
		[CompilerGenerated]
		internal get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 7
	}

	public WeaponChargeShield() { }

	private void OnDestroy() { }

	private void Start() { }

	private void Update() { }

	internal static bool 丁丐丒七丗丄丑且丙(东与一丈丄丅丒丟丁 一丙丈丅丑一世丛丑, Collider 上丆与万丕丐丌丌丕, Vector3 丌不丆丄丌专三丆丈, float 丙世上丂业万丅丝丛 = 0, string 丄万上丆与丘且一丆 = "") { }

	internal void 七丝丟专东东丙与不() { }

	[CompilerGenerated]
	private void 丆东丄一丅丐丘与丆(bool 丞丟丟上七丗不下丐) { }

	internal void 下丗丐下丐不丝丐丐() { }

	private void 与丛丄一丙世世丁丛() { }

	[CompilerGenerated]
	internal bool 专丗专万丌世丌丑丗() { }

	[IteratorStateMachine(typeof(丅丅丟上不丕专丏丟))]
	private IEnumerator 丗上业一丞丆三丛七() { }

	private bool 丗丏业丟下丐丝丕不() { }

	internal bool 丝丘丁与丗上丂上三(Collider 上丆与万丕丐丌丌丕) { }

	private bool 丝丘丁与丗上丂上三(Vector3 丁丞丗丕丞下丒丌三) { }

}
