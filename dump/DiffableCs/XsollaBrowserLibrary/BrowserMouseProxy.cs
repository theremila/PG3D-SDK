//Type is in global namespace

internal class BrowserMouseProxy : BaseQueueProxy, IBrowserMouseInput
{
	private readonly IBrowserMouseInput driver; //Field offset: 0x18

	public BrowserMouseProxy(IBrowserMouseInput driver, ConcurrentQueue<IBrowserCommand> commands) { }

	private override IBrowserCommand IBrowserMouseInput.Click(decimal x, decimal y, Action<Decimal, Decimal> callback) { }

	private override IBrowserCommand IBrowserMouseInput.MoveTo(decimal x, decimal y, Action<Decimal, Decimal> callback) { }

}
