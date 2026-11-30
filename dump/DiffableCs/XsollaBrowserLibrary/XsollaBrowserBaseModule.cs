//Type is in global namespace

public class XsollaBrowserBaseModule : MonoBehaviour, IXsollaBaseModule, IDisposable
{
	[CompilerGenerated]
	private sealed class <InitCoroutine>d__12 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public XsollaBrowserBaseModule <>4__this; //Field offset: 0x20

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
		public <InitCoroutine>d__12(int <>1__state) { }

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

	[CompilerGenerated]
	private Action<String> LogEvent; //Field offset: 0x20
	[CompilerGenerated]
	private IBrowserDriver <Driver>k__BackingField; //Field offset: 0x28
	protected XsollaBrowser browser; //Field offset: 0x30
	protected MainThreadCallback mainThreadCallback; //Field offset: 0x38

	public override event Action<String> LogEvent
	{
		[CompilerGenerated]
		 add { } //Length: 172
		[CompilerGenerated]
		 remove { } //Length: 172
	}

	protected private IBrowserDriver Driver
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public XsollaBrowserBaseModule() { }

	[CompilerGenerated]
	private bool <InitCoroutine>b__12_0() { }

	[CompilerGenerated]
	public override void add_LogEvent(Action<String> value) { }

	protected void Awake() { }

	public override void Dispose() { }

	[CompilerGenerated]
	protected IBrowserDriver get_Driver() { }

	[IteratorStateMachine(typeof(<InitCoroutine>d__12))]
	private IEnumerator InitCoroutine() { }

	private bool Initialize() { }

	private override void IXsollaBaseModule.SetDriver(IBrowserDriver driver) { }

	protected override void Log(string message, int lineNumber = 0, string caller = null) { }

	protected override void OnDestroy() { }

	[CompilerGenerated]
	public override void remove_LogEvent(Action<String> value) { }

	[CompilerGenerated]
	private void set_Driver(IBrowserDriver value) { }

}
