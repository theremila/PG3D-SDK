//Type is in global namespace

internal class BuyCellAnimationRunner : AnimationRunner
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Action <>9__8_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal void 丁一丞丛丑丆与丏专() { }

	}

	[CompilerGenerated]
	private sealed class 业丂丟丝丕丞三丆丞 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public BuyCellAnimationRunner <>4__this; //Field offset: 0x20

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
		public 业丂丟丝丕丞三丆丞(int <>1__state) { }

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

	[SerializeField]
	private GameObject animation; //Field offset: 0x20
	[SerializeField]
	private AudioSource sound; //Field offset: 0x28
	[SerializeField]
	private float stopDelay; //Field offset: 0x30
	private Action 上丂下丈上丂丗丞与; //Field offset: 0x38
	private Coroutine 丘万专一丑下丝东丅; //Field offset: 0x40
	private IDisposable 丆丏专且专丝丕丆丑; //Field offset: 0x48

	public BuyCellAnimationRunner() { }

	private void OnDisable() { }

	internal virtual void 一丞三丞丘丅丆丐丂(Action 东七下丆且丗东丏丞) { }

	[IteratorStateMachine(typeof(业丂丟丝丕丞三丆丞))]
	private IEnumerator 与业丟丁世业下丁丁() { }

	private void 丒丈专东丑且丅丌丘() { }

}
