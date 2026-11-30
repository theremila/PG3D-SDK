//Type is in global namespace

internal class BrowserInputProxy : BaseQueueProxy, IBrowserInput
{
	private readonly IBrowserInput driver; //Field offset: 0x18

	public override IBrowserKeyboardInput Keyboard
	{
		 get { } //Length: 173
	}

	public override IBrowserMouseInput Mouse
	{
		 get { } //Length: 170
	}

	public BrowserInputProxy(IBrowserInput driver, ConcurrentQueue<IBrowserCommand> commands) { }

	public override IBrowserKeyboardInput get_Keyboard() { }

	public override IBrowserMouseInput get_Mouse() { }

}
