//Type is in global namespace

internal interface IBrowserNavigation
{

	public IBrowserCommand Back(Action<String> callback = null) { }

	public IBrowserCommand Forward(Action<String> callback = null) { }

	public IBrowserCommand GetUrl(Action<String> callback) { }

	public IBrowserCommand SetOnAlertListener(Action<Dialog> callback) { }

	public IBrowserCommand SetOnPopupListener(Action<String> callback) { }

	public IBrowserCommand To(string url, Action<String> callback = null) { }

}
