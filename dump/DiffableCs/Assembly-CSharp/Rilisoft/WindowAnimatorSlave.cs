namespace Rilisoft;

public class WindowAnimatorSlave : MonoBehaviour, 丕丘一丅丄且丕下丟
{
	[CompilerGenerated]
	private sealed class 世且业丐一且丝丂丛 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public WindowAnimatorSlave <>4__this; //Field offset: 0x20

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
		public 世且业丐一且丝丂丛(int <>1__state) { }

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
	private FogSettings _fogSettings; //Field offset: 0x20
	private WindowAnimator 专七丟世不丄丂丌万; //Field offset: 0x28
	[SerializeField]
	private UIViewport uiCameraScaler; //Field offset: 0x30

	public WindowAnimatorSlave() { }

	public override void AnimationStarting(WindowAnimator 业丂丄且丞丁七丒下) { }

	public override void AnimationStopped() { }

	[IteratorStateMachine(typeof(世且业丐一且丝丂丛))]
	private IEnumerator 且丛丕下世专丏丅世() { }

}
