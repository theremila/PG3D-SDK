namespace Rilisoft;

internal abstract class LobbyItemEffectPerInterval : LobbyItemEffectHandler
{
	[CompilerGenerated]
	private sealed class 下丅不业丆不丕丑丌
	{
		public string rewardedItemId; //Field offset: 0x10

		public 下丅不业丆不丕丑丌() { }

		internal void 丈丛世不业与一一业(丘三且丁丈丅一东世 _) { }

	}

	[CompilerGenerated]
	private sealed class 丗丞丆东丏丈丏丝丕 : IEnumerator<Object>, IEnumerator, IDisposable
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
		public 丗丞丆东丏丈丏丝丕(int <>1__state) { }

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

	internal static readonly 丄丝上与专不万丘丙 丄东丗丑丗七丌专三; //Field offset: 0x0
	private Coroutine 丆丅三丒丙万丝东丂; //Field offset: 0x30

	protected abstract 业丐丙一丏一丝丌东 丙七丛丗丙世丘世丙
	{
		 get { } //Length: 0
	}

	private static LobbyItemEffectPerInterval() { }

	protected LobbyItemEffectPerInterval() { }

	protected virtual void OnEnable() { }

	public virtual void Remove() { }

	protected abstract bool 上丞世丏丌丑丏丞且(int 世丐与三且丘丄且下) { }

	[IteratorStateMachine(typeof(丗丞丆东丏丈丏丝丕))]
	private IEnumerator 丏东丏万丞不世丝东() { }

	protected abstract 业丐丙一丏一丝丌东 丐业东一不丘世丁丝() { }

	internal void 丘丙丄丘不丒丆丄丐() { }

	protected virtual void 丙一丈丞上万丑业丝() { }

}
