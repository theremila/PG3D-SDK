namespace Xsolla.Core.Browser;

internal class XsollaInAppBrowser : MonoBehaviour, IInAppBrowser
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass24_0
	{
		public Action action; //Field offset: 0x10

		public <>c__DisplayClass24_0() { }

		internal void <AddCloseHandler>b__0(BrowserCloseInfo _) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass25_0
	{
		public Action<String> callback; //Field offset: 0x10

		public <>c__DisplayClass25_0() { }

		internal void <AddUrlChangeHandler>b__0(IXsollaBrowser browser, string url) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass26_0
	{
		public Action callback; //Field offset: 0x10

		public <>c__DisplayClass26_0() { }

		internal void <AddInitHandler>b__0(IXsollaBrowser browser) { }

	}

	[SerializeField]
	private GameObject BrowserPrefab; //Field offset: 0x20
	[SerializeField]
	private bool IsDontDestroyOnLoad; //Field offset: 0x28
	private GameObject BrowserObject; //Field offset: 0x30
	private SinglePageBrowser2D SinglePageBrowser; //Field offset: 0x38
	private XsollaBrowser XsollaBrowser; //Field offset: 0x40
	[CompilerGenerated]
	private Action OpenEvent; //Field offset: 0x48
	[CompilerGenerated]
	private Action<BrowserCloseInfo> CloseEvent; //Field offset: 0x50
	[CompilerGenerated]
	private Action<String> UrlChangeEvent; //Field offset: 0x58
	[CompilerGenerated]
	private Action<String, Action> AlertDialogEvent; //Field offset: 0x60
	[CompilerGenerated]
	private Action<String, Action, Action> ConfirmDialogEvent; //Field offset: 0x68

	public override event Action<String, Action> AlertDialogEvent
	{
		[CompilerGenerated]
		 add { } //Length: 172
		[CompilerGenerated]
		 remove { } //Length: 172
	}

	public override event Action<BrowserCloseInfo> CloseEvent
	{
		[CompilerGenerated]
		 add { } //Length: 172
		[CompilerGenerated]
		 remove { } //Length: 172
	}

	public override event Action<String, Action, Action> ConfirmDialogEvent
	{
		[CompilerGenerated]
		 add { } //Length: 172
		[CompilerGenerated]
		 remove { } //Length: 172
	}

	public override event Action OpenEvent
	{
		[CompilerGenerated]
		 add { } //Length: 158
		[CompilerGenerated]
		 remove { } //Length: 158
	}

	public override event Action<String> UrlChangeEvent
	{
		[CompilerGenerated]
		 add { } //Length: 172
		[CompilerGenerated]
		 remove { } //Length: 172
	}

	public override bool IsOpened
	{
		 get { } //Length: 77
	}

	public XsollaInAppBrowser() { }

	[CompilerGenerated]
	public override void add_AlertDialogEvent(Action<String, Action> value) { }

	[CompilerGenerated]
	public override void add_CloseEvent(Action<BrowserCloseInfo> value) { }

	[CompilerGenerated]
	public override void add_ConfirmDialogEvent(Action<String, Action, Action> value) { }

	[CompilerGenerated]
	public override void add_OpenEvent(Action value) { }

	[CompilerGenerated]
	public override void add_UrlChangeEvent(Action<String> value) { }

	public override void AddCloseHandler(Action action) { }

	public override void AddInitHandler(Action callback) { }

	public override void AddUrlChangeHandler(Action<String> callback) { }

	public override void Close(float delay = 0, bool isManually = false) { }

	private void CreateBrowser() { }

	public override bool get_IsOpened() { }

	private void OnAlertDialogEvent(string message, Action acceptAction) { }

	private void OnBrowserCloseRequest() { }

	private void OnConfirmDialogEvent(string message, Action acceptAction, Action cancelAction) { }

	private void OnUrlChanged(IXsollaBrowser browser, string url) { }

	public override void Open(string url) { }

	[CompilerGenerated]
	public override void remove_AlertDialogEvent(Action<String, Action> value) { }

	[CompilerGenerated]
	public override void remove_CloseEvent(Action<BrowserCloseInfo> value) { }

	[CompilerGenerated]
	public override void remove_ConfirmDialogEvent(Action<String, Action, Action> value) { }

	[CompilerGenerated]
	public override void remove_OpenEvent(Action value) { }

	[CompilerGenerated]
	public override void remove_UrlChangeEvent(Action<String> value) { }

	public override void UpdateSize(int width, int height) { }

}
