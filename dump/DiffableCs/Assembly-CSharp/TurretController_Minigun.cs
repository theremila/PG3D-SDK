//Type is in global namespace

internal sealed class TurretController_Minigun : TurretController_Tower
{
	[CompilerGenerated]
	private sealed class 丟丄丁丈专丐丅丁一 : IEnumerable<Object>, IEnumerable, IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		private int <>l__initialThreadId; //Field offset: 0x20
		private float delay; //Field offset: 0x24
		public float <>3__delay; //Field offset: 0x28
		public TurretController_Minigun <>4__this; //Field offset: 0x30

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
		public 丟丄丁丈专丐丅丁一(int <>1__state) { }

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

	private const float 丐丗丂丌丁丘丘一丙; //Field offset: 0x0
	[Header("Minigun settings")]
	public ParticleSystem gunFlash; //Field offset: 0x1F8
	public Rotator rotator; //Field offset: 0x200
	public AudioClip shotClip; //Field offset: 0x208
	public Transform shotPoint; //Field offset: 0x210
	public Transform shotPoint2; //Field offset: 0x218
	private float 丈丙与丈业丁丄丅下; //Field offset: 0x220
	private float 东丛丒专丘业丒世丆; //Field offset: 0x224
	private float 丆丄丒世不丆且丒世; //Field offset: 0x228
	[Header("Select tracer type")]
	[SerializeField]
	private 上丑丟丈东丆丐丟与 bulletTracer; //Field offset: 0x22C
	private Coroutine 东丏丐丐七丒丗上上; //Field offset: 0x230

	protected virtual bool 下丁丂丞业丘一丂丟
	{
		 get { } //Length: 11
	}

	public TurretController_Minigun() { }

	[IteratorStateMachine(typeof(丟丄丁丈专丐丅丁一))]
	private IEnumerable 上丕七丝不三丒丆一(float 丘丗丙上且三丒丏丛) { }

	protected virtual void 与丗丕三与丏丞七丒() { }

	protected virtual bool 丕丌丁业丑丐丏丒一() { }

	private void 世丒上丘丞万专丅丄() { }

	protected virtual Vector3 丘万万与丗丈专丐丝() { }

	protected virtual void 丘丟丏上丟丗丘不且(Vector3 专丄丝丕丑专丐下丟) { }

	protected virtual void 丝丁世丘世上七丙丑() { }

}
