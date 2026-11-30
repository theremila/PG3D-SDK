namespace UnityStandardAssets.Utility;

public class ParticleSystemDestroyer : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class <Start>d__4 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public ParticleSystemDestroyer <>4__this; //Field offset: 0x20
		private ParticleSystem[] <systems>5__2; //Field offset: 0x28
		private float <stopTime>5__3; //Field offset: 0x30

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
		public <Start>d__4(int <>1__state) { }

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

	public float minDuration; //Field offset: 0x20
	public float maxDuration; //Field offset: 0x24
	private float m_MaxLifetime; //Field offset: 0x28
	private bool m_EarlyStop; //Field offset: 0x2C

	public ParticleSystemDestroyer() { }

	[IteratorStateMachine(typeof(<Start>d__4))]
	private IEnumerator Start() { }

	public void Stop() { }

}
