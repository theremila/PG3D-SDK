//Type is in global namespace

internal sealed class WidgetLayoutDelayed : PGBehaviour
{
	[CompilerGenerated]
	private sealed class 丏丒丌七且丑丙丆万 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public WidgetLayoutDelayed <>4__this; //Field offset: 0x20
		private Enumerator<UIWidget> <>7__wrap1; //Field offset: 0x28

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
		public 丏丒丌七且丑丙丆万(int <>1__state) { }

		private override bool MoveNext() { }

		[DebuggerHidden]
		private override object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

		[DebuggerHidden]
		private override object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private override void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private override void System.IDisposable.Dispose() { }

		private void 丞且下七且丒三且专() { }

	}

	[SerializeField]
	private WidgetLayout widgetLayout; //Field offset: 0x50
	[SerializeField]
	private float stepDelay; //Field offset: 0x58
	private Coroutine 丏丐丌丁丈且丟丐丅; //Field offset: 0x60

	public WidgetLayoutDelayed() { }

	public void Animate() { }

	private void OnDisable() { }

	[IteratorStateMachine(typeof(丏丒丌七且丑丙丆万))]
	private IEnumerator 丟七万丄丏丈丘丗丛() { }

}
