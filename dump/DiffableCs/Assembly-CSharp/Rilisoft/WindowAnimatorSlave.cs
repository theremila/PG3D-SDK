namespace Rilisoft;

public class WindowAnimatorSlave : MonoBehaviour, 丛七上专丄七丁与丈
{
	[CompilerGenerated]
	private sealed class 丄万丄丘丞世丕三丏 : IEnumerator<Object>, IEnumerator, IDisposable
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
		public 丄万丄丘丞世丕三丏(int <>1__state) { }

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
	private WindowAnimator 丄专丂不丂七万丝丒; //Field offset: 0x28
	[SerializeField]
	private UIViewport uiCameraScaler; //Field offset: 0x30

	public WindowAnimatorSlave() { }

	public override void AnimationStarting(WindowAnimator 丂且丈丙且丑丏丗上) { }

	public override void AnimationStopped() { }

	[IteratorStateMachine(typeof(丄万丄丘丞世丕三丏))]
	private IEnumerator 丘丂丌丏丁不丈三一() { }

}
