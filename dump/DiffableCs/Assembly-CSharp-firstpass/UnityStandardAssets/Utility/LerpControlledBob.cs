namespace UnityStandardAssets.Utility;

public class LerpControlledBob
{
	[CompilerGenerated]
	private sealed class <DoBobCycle>d__4 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public LerpControlledBob <>4__this; //Field offset: 0x20
		private float <t>5__2; //Field offset: 0x28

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
		public <DoBobCycle>d__4(int <>1__state) { }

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

	public float BobDuration; //Field offset: 0x10
	public float BobAmount; //Field offset: 0x14
	private float m_Offset; //Field offset: 0x18

	public LerpControlledBob() { }

	[IteratorStateMachine(typeof(<DoBobCycle>d__4))]
	public IEnumerator DoBobCycle() { }

	public float Offset() { }

}
