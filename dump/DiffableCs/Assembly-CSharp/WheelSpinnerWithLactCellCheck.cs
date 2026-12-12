//Type is in global namespace

internal sealed class WheelSpinnerWithLactCellCheck : WheelSpinnerBase
{
	[CompilerGenerated]
	private sealed class 万上丈七丏丕业三下 : IEnumerator<Object>, IEnumerator, IDisposable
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
		public 万上丈七丏丕业三下(int <>1__state) { }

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
	private WheelProgressCellView 丗丞丏与万业丘专业; //Field offset: 0xB8
	private Coroutine 丆丞东万丕丆丛上丝; //Field offset: 0xC0

	public WheelSpinnerWithLactCellCheck() { }

	internal virtual void 丁且上丈丗与丈业东() { }

	internal virtual void 丄业丅一一丙丝丘丗(WheelProgressCellView 丗丞丏与万业丘专业) { }

	[IteratorStateMachine(typeof(万上丈七丏丕业三下))]
	private IEnumerator 下丂丕丁丁下不专丏() { }

	private void 丐世万丙世世丏丙丘() { }

	internal virtual void 丕丁丆上三丂丝下专() { }

	internal virtual void 业东专世丌丟三丌丅() { }

}
