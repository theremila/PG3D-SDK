//Type is in global namespace

internal class BrowserQueryProxy : BaseQueueProxy, IBrowserQuery
{
	private readonly IBrowserQuery driver; //Field offset: 0x18

	public BrowserQueryProxy(IBrowserQuery driver, ConcurrentQueue<IBrowserCommand> commands) { }

	public override IBrowserCommand RunQuery(string script, Action callback = null) { }

}
