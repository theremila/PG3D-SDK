//Type is in global namespace

internal class BrowserRenderProxy : BaseQueueProxy, IBrowserRender
{
	private readonly IBrowserRender driver; //Field offset: 0x18

	public BrowserRenderProxy(IBrowserRender driver, ConcurrentQueue<IBrowserCommand> commands) { }

	private override IBrowserCommand IBrowserRender.GetScreenshot(Action<Byte[]> callback) { }

	public override IBrowserCommand SetViewport(int width, int height, Action<Int32, Int32> callback) { }

}
