//Type is in global namespace

internal class BrowserNavigationProxy : BaseQueueProxy, IBrowserNavigation
{
	private readonly IBrowserNavigation driver; //Field offset: 0x18

	public BrowserNavigationProxy(IBrowserNavigation driver, ConcurrentQueue<IBrowserCommand> commands) { }

	public override IBrowserCommand Back(Action<String> callback = null) { }

	public override IBrowserCommand Forward(Action<String> callback = null) { }

	private override IBrowserCommand IBrowserNavigation.GetUrl(Action<String> callback) { }

	private override IBrowserCommand IBrowserNavigation.To(string url, Action<String> callback) { }

	public override IBrowserCommand SetOnAlertListener(Action<Dialog> callback) { }

	public override IBrowserCommand SetOnPopupListener(Action<String> callback) { }

}
