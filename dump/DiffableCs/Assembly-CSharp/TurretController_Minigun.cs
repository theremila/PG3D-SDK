//Type is in global namespace

internal sealed class TurretController_Minigun : TurretController_Tower
{
	[CompilerGenerated]
	private sealed class 上丂上丁丙一丁业上 : IEnumerable<Object>, IEnumerable, IEnumerator<Object>, IEnumerator, IDisposable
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
		public 上丂上丁丙一丁业上(int <>1__state) { }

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

	private const float 丞丑丟丁东丒丌丈专; //Field offset: 0x0
	[Header("Minigun settings")]
	public ParticleSystem gunFlash; //Field offset: 0x1F8
	public Rotator rotator; //Field offset: 0x200
	public AudioClip shotClip; //Field offset: 0x208
	public Transform shotPoint; //Field offset: 0x210
	public Transform shotPoint2; //Field offset: 0x218
	private float 丈丌丂丏与东且丒丏; //Field offset: 0x220
	private float 七丑丐下专七三一丈; //Field offset: 0x224
	private float 丘丆上世上下三与丈; //Field offset: 0x228
	[Header("Select tracer type")]
	[SerializeField]
	private 丝专七丌丟丞丗世万 bulletTracer; //Field offset: 0x22C
	private Coroutine 丌丞三丅丂丗万丛一; //Field offset: 0x230

	protected virtual bool 七一业丟丂丄东丒丙
	{
		 get { } //Length: 11
	}

	public TurretController_Minigun() { }

	[IteratorStateMachine(typeof(上丂上丁丙一丁业上))]
	private IEnumerable 一世丅丁丈丙丂东丏(float 丄专丄世与与丆丏丙) { }

	protected virtual bool 丒丙丅七丂丁丑丕不() { }

	protected virtual Vector3 业丌丗丁丂丏丘丘万() { }

	protected virtual void 丛不丈三丁东丏且丛() { }

	protected virtual void 丛丘下丙丝丘上丝丒(Vector3 世丘丆七且丕与丈且) { }

	private void 丝且且丟下下专且七() { }

	protected virtual void 丟丗丁丒丑一丏丟不() { }

}
