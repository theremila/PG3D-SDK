namespace PuppeteerSharp;

[DebuggerDisplay("{DebuggerDisplay,nq}")]
internal class ElementHandle : JSHandle, IElementHandle, IJSHandle, IAsyncDisposable
{
	private readonly FrameManager _frameManager; //Field offset: 0x38
	private readonly ILogger<ElementHandle> _logger; //Field offset: 0x40
	[CompilerGenerated]
	private readonly IPage <Page>k__BackingField; //Field offset: 0x48
	[CompilerGenerated]
	private readonly Frame <Frame>k__BackingField; //Field offset: 0x50

	internal Frame Frame
	{
		[CompilerGenerated]
		internal get { } //Length: 5
	}

	internal ElementHandle(ExecutionContext context, CDPSession client, RemoteObject remoteObject, IFrame frame, IPage page, FrameManager frameManager) { }

	[CompilerGenerated]
	internal Frame get_Frame() { }

}
