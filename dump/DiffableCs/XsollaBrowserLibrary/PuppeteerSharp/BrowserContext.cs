namespace PuppeteerSharp;

internal class BrowserContext
{
	private readonly Connection _connection; //Field offset: 0x10
	[CompilerGenerated]
	private EventHandler<TargetChangedArgs> TargetChanged; //Field offset: 0x18
	[CompilerGenerated]
	private EventHandler<TargetChangedArgs> TargetCreated; //Field offset: 0x20
	[CompilerGenerated]
	private EventHandler<TargetChangedArgs> TargetDestroyed; //Field offset: 0x28
	[CompilerGenerated]
	private readonly string <Id>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private readonly Browser <Browser>k__BackingField; //Field offset: 0x38

	public Browser Browser
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public override string Id
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	internal BrowserContext(Connection connection, Browser browser, string contextId) { }

	[CompilerGenerated]
	public Browser get_Browser() { }

	[CompilerGenerated]
	public override string get_Id() { }

	public override Task<IPage> NewPageAsync() { }

	internal void OnTargetChanged(Browser browser, TargetChangedArgs args) { }

	internal void OnTargetCreated(Browser browser, TargetChangedArgs args) { }

	internal void OnTargetDestroyed(Browser browser, TargetChangedArgs args) { }

}
