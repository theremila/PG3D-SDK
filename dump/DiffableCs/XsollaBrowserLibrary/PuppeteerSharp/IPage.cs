namespace PuppeteerSharp;

internal interface IPage : IDisposable, IAsyncDisposable
{

	public event EventHandler<DialogEventArgs> Dialog
	{
		[CompilerGenerated]
		 add { } //Length: 0
		[CompilerGenerated]
		 remove { } //Length: 0
	}

	public event EventHandler<PopupEventArgs> Popup
	{
		[CompilerGenerated]
		 add { } //Length: 0
		[CompilerGenerated]
		 remove { } //Length: 0
	}

	public ICDPSession Client
	{
		 get { } //Length: 0
	}

	public IKeyboard Keyboard
	{
		 get { } //Length: 0
	}

	public IMouse Mouse
	{
		 get { } //Length: 0
	}

	public string Url
	{
		 get { } //Length: 0
	}

	[CompilerGenerated]
	public void add_Dialog(EventHandler<DialogEventArgs> value) { }

	[CompilerGenerated]
	public void add_Popup(EventHandler<PopupEventArgs> value) { }

	public Task CloseAsync(PageCloseOptions options = null) { }

	public Task<T> EvaluateExpressionAsync(string script) { }

	public ICDPSession get_Client() { }

	public IKeyboard get_Keyboard() { }

	public IMouse get_Mouse() { }

	public string get_Url() { }

	public Task<IResponse> GoBackAsync(NavigationOptions options = null) { }

	public Task<IResponse> GoForwardAsync(NavigationOptions options = null) { }

	public Task<IResponse> GoToAsync(string url, Nullable<Int32> timeout = null, WaitUntilNavigation[] waitUntil = null) { }

	[CompilerGenerated]
	public void remove_Dialog(EventHandler<DialogEventArgs> value) { }

	[CompilerGenerated]
	public void remove_Popup(EventHandler<PopupEventArgs> value) { }

	public Task<Byte[]> ScreenshotDataAsync(ScreenshotOptions options) { }

	public Task SetUserAgentAsync(string userAgent, UserAgentMetadata userAgentData = null) { }

	public Task SetViewportAsync(ViewPortOptions viewport) { }

	public Task<IJSHandle> WaitForFunctionAsync(string script, Object[] args) { }

}
