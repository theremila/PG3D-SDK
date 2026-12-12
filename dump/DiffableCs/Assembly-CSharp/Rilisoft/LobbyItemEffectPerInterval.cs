namespace Rilisoft;

internal abstract class LobbyItemEffectPerInterval : LobbyItemEffectHandler
{
	[CompilerGenerated]
	private sealed class 不丞丆丗丞丒丂专丟
	{
		public string rewardedItemId; //Field offset: 0x10

		public 不丞丆丗丞丒丂专丟() { }

		internal void 丕丝丗三丕丐专丂世(上世与与丅丝世丞丛 _) { }

	}

	[CompilerGenerated]
	private sealed class 丘不丙丄丑丌丟上丂 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public LobbyItemEffectPerInterval <>4__this; //Field offset: 0x20
		private WaitForSecondsRealtime <waitForSecondsRealtime>5__2; //Field offset: 0x28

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
		public 丘不丙丄丑丌丟上丂(int <>1__state) { }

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

	internal static readonly 丄与三丈三丟下丟丞 七丒丑丝丌丒丕一业; //Field offset: 0x0
	private Coroutine 业丕丟七三不丅丛丘; //Field offset: 0x30

	protected abstract 丟与丌丘与丑丐丒丞 丐丗专东七且丈三丝
	{
		 get { } //Length: 0
	}

	private static LobbyItemEffectPerInterval() { }

	protected LobbyItemEffectPerInterval() { }

	protected virtual void OnEnable() { }

	public virtual void Remove() { }

	protected abstract bool 七下丘专丐丕上丒上(int 丄上丄丄三丛丕三丗) { }

	[IteratorStateMachine(typeof(丘不丙丄丑丌丟上丂))]
	private IEnumerator 丅万丞丂东七与丂丌() { }

	internal void 丆丂业丈丑丌不丗一() { }

	protected abstract 丟与丌丘与丑丐丒丞 三丘东丛与丁三不丕() { }

	protected virtual void 世丅专与且万丌丗七() { }

}
