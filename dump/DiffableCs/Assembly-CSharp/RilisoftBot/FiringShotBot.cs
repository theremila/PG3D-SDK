namespace RilisoftBot;

internal class FiringShotBot : BaseShootingBot, 丑丛丁丆下丂丈丑万, 丈丒三上丕业七上丙, 丏专丙丂一不丟丙且
{
	[CompilerGenerated]
	private sealed class 丆上丛且丞万丙丄丌 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public FiringShotBot <>4__this; //Field offset: 0x20
		public ParticleSystem effect; //Field offset: 0x28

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
		public 丆上丛且丞万丙丄丌(int <>1__state) { }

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
	private sealed class 上上不丈丒一下丕不 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public FiringShotBot <>4__this; //Field offset: 0x20
		public GameObject effect; //Field offset: 0x28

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
		public 上上不丈丒一下丕不(int <>1__state) { }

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
	private sealed class 丕丗丛且东业丈丒丝 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public FiringShotBot <>4__this; //Field offset: 0x20
		public ParticleSystem effect; //Field offset: 0x28
		public Transform pointFire; //Field offset: 0x30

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
		public 丕丗丛且东业丈丒丝(int <>1__state) { }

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

	private bool 丄丙丟三丒丂丒丑丐; //Field offset: 0x378
	[Header("Firing settings")]
	[Range(0.1, 1)]
	public float chanceMakeDamage; //Field offset: 0x37C
	public float timeShowFireEffect; //Field offset: 0x380
	public bool checkCanDamagePlayer; //Field offset: 0x384

	public override float 下业不丛丟丁东且不
	{
		 get { } //Length: 9
		 set { } //Length: 9
	}

	public FiringShotBot() { }

	public override float get_p_chanceMakeDamage() { }

	private void OnEnable() { }

	public override void set_p_chanceMakeDamage(float 丞丟丙丅下万丒丙七) { }

	protected virtual void 一丑丄丁丌东丘专万(int 与丕下不丆且丈一丒) { }

	protected virtual void 丅丞东丞七丆丅东下() { }

	private ParticleSystem 下上上丐且七业丂下() { }

	protected virtual void 与东丌下丛且丂丗丁(Transform 三丟世丏丅三丐丄万, GameObject 上世业且丁丝且丆丘, bool 丛且丑丐上业业丑不 = false, float 丘丄丏丙丞三丝东丝 = 0, float 丄万不丞业丒丝一丞 = 2, float 下丁丁专丒万丘下丆 = 10) { }

	[IteratorStateMachine(typeof(上上不丈丒一下丕不))]
	private IEnumerator 世业与丈且业丌丁下(GameObject 七不与丅丛丌下东三) { }

	[IteratorStateMachine(typeof(丆上丛且丞万丙丄丌))]
	private IEnumerator 世业与丈且业丌丁下(ParticleSystem 七不与丅丛丌下东三) { }

	[IteratorStateMachine(typeof(丕丗丛且东业丈丒丝))]
	private IEnumerator 世业与丈且业丌丁下(Transform 三丟世丏丅三丐丄万, ParticleSystem 七不与丅丛丌下东三) { }

	protected virtual void 丙不丒下丏七丅业世() { }

}
