namespace Xsolla.Core.Browser;

internal class SinglePageBrowser2D : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Action<String> <>9__22_0; //Field offset: 0x8
		public static Action<Int32, Int32> <>9__23_1; //Field offset: 0x10

		private static <>c() { }

		public <>c() { }

		internal void <Awake>b__22_0(string s) { }

		internal void <Start>b__23_1(int width, int height) { }

	}

	[CompilerGenerated]
	private sealed class <Start>d__23 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public SinglePageBrowser2D <>4__this; //Field offset: 0x20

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
		public <Start>d__23(int <>1__state) { }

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
	private Button CloseButton; //Field offset: 0x20
	[SerializeField]
	private Button BackButton; //Field offset: 0x28
	[SerializeField]
	private Vector2Int Viewport; //Field offset: 0x30
	[SerializeField]
	private GameObject PreloaderPrefab; //Field offset: 0x38
	[CompilerGenerated]
	private Action<IXsollaBrowser> BrowserInitEvent; //Field offset: 0x40
	[CompilerGenerated]
	private Action BrowserCloseRequest; //Field offset: 0x48
	[CompilerGenerated]
	private Action<String, Action> AlertDialogEvent; //Field offset: 0x50
	[CompilerGenerated]
	private Action<String, Action, Action> ConfirmDialogEvent; //Field offset: 0x58
	private XsollaBrowser xsollaBrowser; //Field offset: 0x60
	private Display2DBehaviour display; //Field offset: 0x68
	private Keyboard2DBehaviour keyboard; //Field offset: 0x70
	private Mouse2DBehaviour mouse; //Field offset: 0x78
	private string urlBeforePopup; //Field offset: 0x80
	private Preloader2DBehaviour preloader; //Field offset: 0x88

	public event Action<String, Action> AlertDialogEvent
	{
		[CompilerGenerated]
		 add { } //Length: 172
		[CompilerGenerated]
		 remove { } //Length: 172
	}

	public event Action BrowserCloseRequest
	{
		[CompilerGenerated]
		 add { } //Length: 158
		[CompilerGenerated]
		 remove { } //Length: 158
	}

	public event Action<IXsollaBrowser> BrowserInitEvent
	{
		[CompilerGenerated]
		 add { } //Length: 172
		[CompilerGenerated]
		 remove { } //Length: 172
	}

	public event Action<String, Action, Action> ConfirmDialogEvent
	{
		[CompilerGenerated]
		 add { } //Length: 172
		[CompilerGenerated]
		 remove { } //Length: 172
	}

	public SinglePageBrowser2D() { }

	[CompilerGenerated]
	private void <Awake>b__22_1(string popupUrl) { }

	[CompilerGenerated]
	private void <Awake>b__22_2(string currentUrl) { }

	[CompilerGenerated]
	private void <Awake>b__22_3(string newUrl) { }

	[CompilerGenerated]
	private void <OnBackButtonPressed>b__31_0(string newUrl) { }

	[CompilerGenerated]
	private bool <Start>b__23_0() { }

	[CompilerGenerated]
	public void add_AlertDialogEvent(Action<String, Action> value) { }

	[CompilerGenerated]
	public void add_BrowserCloseRequest(Action value) { }

	[CompilerGenerated]
	public void add_BrowserInitEvent(Action<IXsollaBrowser> value) { }

	[CompilerGenerated]
	public void add_ConfirmDialogEvent(Action<String, Action, Action> value) { }

	private void Awake() { }

	private void CloseAlert(XsollaBrowserDialog dialog) { }

	private void DestroyPreloader() { }

	private void EnableCloseButton() { }

	private string GetBrowserPath() { }

	private string GetBrowserPlatform() { }

	private void HandleBrowserDialog(XsollaBrowserDialog dialog) { }

	private void OnBackButtonPressed() { }

	private void OnCloseButtonPressed() { }

	private void OnDestroy() { }

	private void OnKeyboardEscapePressed() { }

	[CompilerGenerated]
	public void remove_AlertDialogEvent(Action<String, Action> value) { }

	[CompilerGenerated]
	public void remove_BrowserCloseRequest(Action value) { }

	[CompilerGenerated]
	public void remove_BrowserInitEvent(Action<IXsollaBrowser> value) { }

	[CompilerGenerated]
	public void remove_ConfirmDialogEvent(Action<String, Action, Action> value) { }

	public void SetViewport(Vector2Int viewport) { }

	private void ShowConfirmAlertPopup(XsollaBrowserDialog dialog) { }

	private void ShowSimpleAlertPopup(XsollaBrowserDialog dialog) { }

	[IteratorStateMachine(typeof(<Start>d__23))]
	private IEnumerator Start() { }

}
