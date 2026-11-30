//Type is in global namespace

internal sealed class TaskUIImposterModeScan : TaskUIImposterModeAbstract
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Action<UILabel> <>9__18_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal void 丗且丗丞下一丌下丅(UILabel x) { }

	}

	public class ScanData
	{
		public List<String> values; //Field offset: 0x10

		public ScanData() { }

	}

	[CompilerGenerated]
	private sealed class 世七丏丝丄世一丝丝 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public TaskUIImposterModeScan <>4__this; //Field offset: 0x20
		private float <scanStepValue>5__2; //Field offset: 0x28
		private int <currentScanStep>5__3; //Field offset: 0x2C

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
		public 世七丏丝丄世一丝丝(int <>1__state) { }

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
	private float barTime; //Field offset: 0x68
	[SerializeField]
	private List<UILabel> scanLabels; //Field offset: 0x70
	[SerializeField]
	private List<ScanData> labelsValues; //Field offset: 0x78
	[SerializeField]
	private UISprite progressBar; //Field offset: 0x80
	[SerializeField]
	private UILabel timerLabel; //Field offset: 0x88
	[SerializeField]
	private UILabel percentLabel; //Field offset: 0x90
	[SerializeField]
	private GameObject completeMessage; //Field offset: 0x98
	[SerializeField]
	private AudioClip fillingClip; //Field offset: 0xA0
	[SerializeField]
	private AudioSource audioSource; //Field offset: 0xA8
	private float 下丘不丈七下丙丕上; //Field offset: 0xB0
	private Coroutine 且丘丙丏丄丐丕丙丗; //Field offset: 0xB8

	public TaskUIImposterModeScan() { }

	protected virtual void OnEnable() { }

	private void 丅东专万丐不业丘且() { }

	[IteratorStateMachine(typeof(世七丏丝丄世一丝丝))]
	private IEnumerator 丈丏丁一七丙丑丘丙() { }

	protected virtual void 丑万丙丈与丒丆丘七() { }

	[CompilerGenerated]
	private void 丒丗丄丏丙丑不丆东() { }

	private void 专丄丁丒下万丙丕丐() { }

	protected virtual void 丕丙七万丛业丑万万() { }

	private void 丞业下丘万万一丏与() { }

}
