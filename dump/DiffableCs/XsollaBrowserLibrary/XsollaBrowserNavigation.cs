//Type is in global namespace

public class XsollaBrowserNavigation : XsollaBrowserBaseModule, IXsollaBrowserNavigation
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass8_0
	{
		public string url; //Field offset: 0x10
		public XsollaBrowserNavigation <>4__this; //Field offset: 0x18
		public IXsollaBrowser browser; //Field offset: 0x20

		public <>c__DisplayClass8_0() { }

		internal void <UrlChangeCoroutine>b__0(string newUrl) { }

	}

	[CompilerGenerated]
	private sealed class <UrlChangeCoroutine>d__8 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public string url; //Field offset: 0x20
		public XsollaBrowserNavigation <>4__this; //Field offset: 0x28
		public IXsollaBrowser browser; //Field offset: 0x30
		private <>c__DisplayClass8_0 <>8__1; //Field offset: 0x38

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
		public <UrlChangeCoroutine>d__8(int <>1__state) { }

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

	private Dictionary<Object, Action`2<IXsollaBrowser, String>> subscribers; //Field offset: 0x40
	[CompilerGenerated]
	private Action<IXsollaBrowser, String> urlChangedEvent; //Field offset: 0x48

	private event Action<IXsollaBrowser, String> urlChangedEvent
	{
		[CompilerGenerated]
		private add { } //Length: 172
		[CompilerGenerated]
		private remove { } //Length: 172
	}

	public override event Action<IXsollaBrowser, String> UrlChangedEvent
	{
		 add { } //Length: 306
		 remove { } //Length: 327
	}

	public XsollaBrowserNavigation() { }

	[CompilerGenerated]
	private void add_urlChangedEvent(Action<IXsollaBrowser, String> value) { }

	public override void add_UrlChangedEvent(Action<IXsollaBrowser, String> value) { }

	public override void Back(Action<String> callback = null) { }

	public override void Forward(Action<String> callback = null) { }

	private override void IXsollaBrowserNavigation.GetUrl(Action<String> callback) { }

	private override void IXsollaBrowserNavigation.To(string url, Action<String> callback) { }

	[CompilerGenerated]
	private void remove_urlChangedEvent(Action<IXsollaBrowser, String> value) { }

	public override void remove_UrlChangedEvent(Action<IXsollaBrowser, String> value) { }

	public override void SetOnAlertListener(Action<Dialog> callback) { }

	public override void SetOnPopupListener(Action<String> callback) { }

	protected override void Start() { }

	[IteratorStateMachine(typeof(<UrlChangeCoroutine>d__8))]
	private IEnumerator UrlChangeCoroutine(IXsollaBrowser browser, string url) { }

}
