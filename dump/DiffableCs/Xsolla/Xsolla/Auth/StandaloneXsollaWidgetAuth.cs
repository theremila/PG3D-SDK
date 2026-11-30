namespace Xsolla.Auth;

internal class StandaloneXsollaWidgetAuth
{
	private Action OnSuccess; //Field offset: 0x10
	private Action<Error> OnError; //Field offset: 0x18
	private Action OnCancel; //Field offset: 0x20
	private IInAppBrowser BrowserInstance; //Field offset: 0x28

	public StandaloneXsollaWidgetAuth() { }

	private void OnBrowserClose(BrowserCloseInfo info) { }

	private void OnBrowserUrlChange(string newUrl) { }

	public void Perform(Action onSuccess, Action<Error> onError, Action onCancel) { }

	private void UnsubscribeFromBrowser() { }

}
