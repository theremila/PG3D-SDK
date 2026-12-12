//Type is in global namespace

public class AnimationCoroutineRunner : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class 业东丗丙丏丂丏丌丗 : IEnumerator<Object>, IEnumerator, IDisposable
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
		public 业东丗丙丏丂丏丌丗(int <>1__state) { }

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

	[IteratorStateMachine(typeof(业东丗丙丏丂丏丌丗))]
	public IEnumerator Play(Animation 下七丒三丗丏丟丈丏, string 丅东东万丄三丝丌丞, bool 专一丟东且丙丂世丗, Action 一丝丙一丅三不丒丞) { }

	public void StartPlay(Animation 下七丒三丗丏丟丈丏, string 丅东东万丄三丝丌丞, bool 专一丟东且丙丂世丗, Action 一丝丙一丅三不丒丞) { }

}
