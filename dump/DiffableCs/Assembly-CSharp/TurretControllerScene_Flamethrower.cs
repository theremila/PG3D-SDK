//Type is in global namespace

internal sealed class TurretControllerScene_Flamethrower : TurretControllerScene_Tower
{
	[CompilerGenerated]
	private sealed class 丞丈与丟丕下下丛且 : IEnumerable<Object>, IEnumerable, IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		private int <>l__initialThreadId; //Field offset: 0x20
		private float delay; //Field offset: 0x24
		public float <>3__delay; //Field offset: 0x28
		public TurretControllerScene_Flamethrower <>4__this; //Field offset: 0x30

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
		public 丞丈与丟丕下下丛且(int <>1__state) { }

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

	[Header("Flamethrower settings")]
	public ParticleSystem gunFlash; //Field offset: 0x2A0
	public AudioClip shotClip; //Field offset: 0x2A8
	public Transform shotPoint; //Field offset: 0x2B0
	public Transform shotPoint2; //Field offset: 0x2B8
	public float damageAngle; //Field offset: 0x2C0
	private Coroutine 丌丞三丅丂丗万丛一; //Field offset: 0x2C8

	public TurretControllerScene_Flamethrower() { }

	[IteratorStateMachine(typeof(丞丈与丟丕下下丛且))]
	private IEnumerable 一世丅丁丈丙丂东丏(float 丄专丄世与与丆丏丙) { }

	protected virtual void 丟丗丁丒丑一丏丟不() { }

}
