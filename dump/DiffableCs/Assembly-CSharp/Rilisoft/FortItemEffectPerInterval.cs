namespace Rilisoft;

public abstract class FortItemEffectPerInterval : FortItemEffectHandler
{
	[CompilerGenerated]
	private sealed class 丏丕丆七丏丅一丛上 : IEnumerator<Object>, IEnumerator, IDisposable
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
		public 丏丕丆七丏丅一丛上(int <>1__state) { }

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

	protected 丙丗丈与东不丗下万 丆下丄丁上丞丕丂专; //Field offset: 0x30
	[SerializeField]
	[七世与丄专丌丁七东]
	protected float TimeLeft; //Field offset: 0x38

	protected abstract long 丙七丛丗丙世丘世丙
	{
		 get { } //Length: 0
	}

	protected FortItemEffectPerInterval() { }

	protected virtual void OnEnable() { }

	public virtual void Remove() { }

	protected abstract bool 上丞世丏丌丑丏丞且(int 世丐与三且丘丄且下) { }

	[IteratorStateMachine(typeof(丏丕丆七丏丅一丛上))]
	private IEnumerator 丏东丏万丞不世丝东() { }

	protected abstract long 丐业东一不丘世丁丝() { }

	protected virtual void 丙一丈丞上万丑业丝() { }

}
