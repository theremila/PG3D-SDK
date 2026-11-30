//Type is in global namespace

public class AnimationCoroutineRunner : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class 丗不丐丗世丏不丑丐 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public bool useTimeScale; //Field offset: 0x20
		public Animation animation; //Field offset: 0x28
		public string clipName; //Field offset: 0x30
		public AnimationCoroutineRunner <>4__this; //Field offset: 0x38
		public Action onComplete; //Field offset: 0x40
		private AnimationState <_currState>5__2; //Field offset: 0x48
		private bool <isPlaying>5__3; //Field offset: 0x50
		private float <_progressTime>5__4; //Field offset: 0x54
		private float <_timeAtLastFrame>5__5; //Field offset: 0x58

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
		public 丗不丐丗世丏不丑丐(int <>1__state) { }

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


	public AnimationCoroutineRunner() { }

	[IteratorStateMachine(typeof(丗不丐丗世丏不丑丐))]
	public IEnumerator Play(Animation 一丅七东丐丐丆丙丅, string 丅丛丈丐丛丌丄丌丘, bool 丛不不丘丘丙专丆丈, Action 丙下丝丒丌下丛七丌) { }

	public void StartPlay(Animation 一丅七东丐丐丆丙丅, string 丅丛丈丐丛丌丄丌丘, bool 丛不不丘丘丙专丆丈, Action 丙下丝丒丌下丛七丌) { }

}
