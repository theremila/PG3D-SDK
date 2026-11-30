//Type is in global namespace

internal sealed class WheelSpinnerWithLactCellCheck : WheelSpinnerBase
{
	[CompilerGenerated]
	private sealed class 丗不丅万丂丗丙业丟 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public WheelSpinnerWithLactCellCheck <>4__this; //Field offset: 0x20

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
		public 丗不丅万丂丗丙业丟(int <>1__state) { }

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
	private float duration; //Field offset: 0x60
	[SerializeField]
	private float lastCellAnimationDuration; //Field offset: 0x64
	[SerializeField]
	private float startSpinDelay; //Field offset: 0x68
	[SerializeField]
	private Animator animator; //Field offset: 0x70
	[SerializeField]
	private string spinAnimationName; //Field offset: 0x78
	[SerializeField]
	private string lastCellAnimationName; //Field offset: 0x80
	[SerializeField]
	private AudioSource audioPlayer; //Field offset: 0x88
	[SerializeField]
	private AudioClip spinSound; //Field offset: 0x90
	[SerializeField]
	private AudioClip lastCellAnimationSound; //Field offset: 0x98
	[SerializeField]
	private GameObject rewardAnimation; //Field offset: 0xA0
	[SerializeField]
	private List<GameObject> disableIfSpin; //Field offset: 0xA8
	[SerializeField]
	private List<GameObject> enableIfSpin; //Field offset: 0xB0
	private WheelProgressCellView 丐下丝丁丁丏丆万丁; //Field offset: 0xB8
	private Coroutine 丞与三不东丄丙丄世; //Field offset: 0xC0

	public WheelSpinnerWithLactCellCheck() { }

	internal virtual void 三丈下丙世上业七上() { }

	private void 且与三丄丞业丝丗丕() { }

	[IteratorStateMachine(typeof(丗不丅万丂丗丙业丟))]
	private IEnumerator 世丄世丆丒专丝丛丅() { }

	internal virtual void 世东丗丌上丒三与丙() { }

	internal virtual void 丛丄丝上丂丅东业不() { }

	internal virtual void 丟七丆丘东丝东丘与(WheelProgressCellView 丐下丝丁丁丏丆万丁) { }

}
