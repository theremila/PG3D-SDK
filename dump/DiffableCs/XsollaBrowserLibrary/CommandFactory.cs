//Type is in global namespace

internal class CommandFactory : IBrowserDriver, IDisposable
{
	private readonly RenderCommands render; //Field offset: 0x10
	private readonly NavigationCommands navigation; //Field offset: 0x18
	private readonly InputCommands input; //Field offset: 0x20
	private readonly QueryCommands query; //Field offset: 0x28

	private override IBrowserInput IBrowserDriver.Input
	{
		private get { } //Length: 5
	}

	private override IBrowserNavigation IBrowserDriver.Navigate
	{
		private get { } //Length: 5
	}

	private override IBrowserQuery IBrowserDriver.Query
	{
		private get { } //Length: 5
	}

	private override IBrowserRender IBrowserDriver.Render
	{
		private get { } //Length: 5
	}

	public CommandFactory() { }

	private override IBrowserInput IBrowserDriver.get_Input() { }

	private override IBrowserNavigation IBrowserDriver.get_Navigate() { }

	private override IBrowserQuery IBrowserDriver.get_Query() { }

	private override IBrowserRender IBrowserDriver.get_Render() { }

	private override void System.IDisposable.Dispose() { }

}
