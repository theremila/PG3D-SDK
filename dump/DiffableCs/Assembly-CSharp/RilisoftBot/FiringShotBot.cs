namespace RilisoftBot;

internal class FiringShotBot : BaseShootingBot, 上丒与丐丗东与万且, 丆一丗丁与不丝世丟, 上三丆且丅丌丏丒专
{
	[CompilerGenerated]
	private sealed class 下丝丈与万丄丈丘丄 : IEnumerator<Object>, IEnumerator, IDisposable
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
		public 下丝丈与万丄丈丘丄(int <>1__state) { }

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
	private sealed class 东丏上七丗业丂万上 : IEnumerator<Object>, IEnumerator, IDisposable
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
		public 东丏上七丗业丂万上(int <>1__state) { }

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
	private sealed class 丞丘丒丕与丑不东丟 : IEnumerator<Object>, IEnumerator, IDisposable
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
		public 丞丘丒丕与丑不东丟(int <>1__state) { }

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

	private bool 且丟下不丏世下万上; //Field offset: 0x378
	[Header("Firing settings")]
	[Range(0.1, 1)]
	public float chanceMakeDamage; //Field offset: 0x37C
	public float timeShowFireEffect; //Field offset: 0x380
	public bool checkCanDamagePlayer; //Field offset: 0x384

	public override float 上业丐上丛丛不丑下
	{
		 get { } //Length: 9
		 set { } //Length: 9
	}

	public FiringShotBot() { }

	public override float get_p_chanceMakeDamage() { }

	private void OnEnable() { }

	public override void set_p_chanceMakeDamage(float 丞丟丟上七丗不下丐) { }

	[IteratorStateMachine(typeof(下丝丈与万丄丈丘丄))]
	private IEnumerator 一丐丕与丒与丞丟丙(GameObject 丘丄且丌丁丐丝丂丅) { }

	[IteratorStateMachine(typeof(丞丘丒丕与丑不东丟))]
	private IEnumerator 一丐丕与丒与丞丟丙(ParticleSystem 丘丄且丌丁丐丝丂丅) { }

	[IteratorStateMachine(typeof(东丏上七丗业丂万上))]
	private IEnumerator 一丐丕与丒与丞丟丙(Transform 丙东上丐丞丝丐业丟, ParticleSystem 丘丄且丌丁丐丝丂丅) { }

	private ParticleSystem 丂丈东万丏丞丛丛丒() { }

	protected virtual void 丏下丄万丑丌丂丆一() { }

	protected virtual void 丏丞丁东且丈丆丐丛(int 丘丞下丌丏丝丞丞丙) { }

	protected virtual void 丑业七专丂丕丐丒业() { }

	protected virtual void 业万丙丛丆丂上下专(Transform 丙东上丐丞丝丐业丟, GameObject 下丑丞丛丛丏世丐丆, bool 丑丑业下专丌世丐丞 = false, float 丘丐丂丂与与丆不上 = 0, float 丆丗丅丅三专东丅丒 = 2, float 丈上七丗丕下丙丗上 = 10) { }

}
