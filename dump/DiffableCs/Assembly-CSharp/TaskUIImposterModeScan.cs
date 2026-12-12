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

		internal void 七丘丙东丛与丁上丂(UILabel x) { }

	}

	public class ScanData
	{
		public List<String> values; //Field offset: 0x10

		public ScanData() { }

	}

	[CompilerGenerated]
	private sealed class 三丗东上且丁丕丅丕 : IEnumerator<Object>, IEnumerator, IDisposable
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
		public 三丗东上且丁丕丅丕(int <>1__state) { }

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
	private float 万世三上三上一丄丒; //Field offset: 0xB0
	private Coroutine 丝丈丅丁丈与丂下丛; //Field offset: 0xB8

	public TaskUIImposterModeScan() { }

	protected virtual void OnEnable() { }

	protected virtual void 一丅世丏丛丆丌丈且() { }

	[CompilerGenerated]
	private void 丁七丞丌丘丞丌一世() { }

	private void 丆丂丅东丘且丐东与() { }

	private void 丈三丒丁丂丝丏业三() { }

	protected virtual void 丈丕丆丏丁丈丛丕丈() { }

	private void 丌专上丂丝专丏丘不() { }

	[IteratorStateMachine(typeof(三丗东上且丁丕丅丕))]
	private IEnumerator 丙东专丗下三下与一() { }

}
