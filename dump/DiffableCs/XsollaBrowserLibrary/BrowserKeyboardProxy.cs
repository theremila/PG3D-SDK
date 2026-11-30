//Type is in global namespace

internal class BrowserKeyboardProxy : BaseQueueProxy, IBrowserKeyboardInput
{
	private readonly IBrowserKeyboardInput driver; //Field offset: 0x18

	public BrowserKeyboardProxy(IBrowserKeyboardInput driver, ConcurrentQueue<IBrowserCommand> commands) { }

	public override IBrowserCommand KeyDown(string key, Action<String> callback = null) { }

	public override IBrowserCommand KeyUp(string key, Action<String> callback = null) { }

	public override IBrowserCommand PressKey(string key, Action<String> callback = null) { }

}
