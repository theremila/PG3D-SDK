namespace Rilisoft;

public abstract class FortItemEffectPerInterval : FortItemEffectHandler
{
	[CompilerGenerated]
	private sealed class 丒业丆丈丁下丐丘丟 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public FortItemEffectPerInterval <>4__this; //Field offset: 0x20
		private WaitForSecondsRealtime <waitForRealSeconds>5__2; //Field offset: 0x28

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
		public 丒业丆丈丁下丐丘丟(int <>1__state) { }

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

	protected 丝世万专不且丑七丕 丄丈丟丈丙下且丘且; //Field offset: 0x30
	[SerializeField]
	[丐丂丅东东丂丂丄丆]
	protected float TimeLeft; //Field offset: 0x38

	protected abstract long 丐丗专东七且丈三丝
	{
		 get { } //Length: 0
	}

	protected FortItemEffectPerInterval() { }

	protected virtual void OnEnable() { }

	public virtual void Remove() { }

	protected abstract bool 七下丘专丐丕上丒上(int 丄上丄丄三丛丕三丗) { }

	[IteratorStateMachine(typeof(丒业丆丈丁下丐丘丟))]
	private IEnumerator 丅万丞丂东七与丂丌() { }

	protected abstract long 三丘东丛与丁三不丕() { }

	protected virtual void 世丅专与且万丌丗七() { }

}
