namespace PuppeteerSharp;

internal class QueuedEventGroup
{
	[CompilerGenerated]
	private ResponseReceivedResponse <ResponseReceivedEvent>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private LoadingFinishedEventResponse <LoadingFinishedEvent>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private LoadingFailedEventResponse <LoadingFailedEvent>k__BackingField; //Field offset: 0x20

	public LoadingFailedEventResponse LoadingFailedEvent
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public LoadingFinishedEventResponse LoadingFinishedEvent
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public ResponseReceivedResponse ResponseReceivedEvent
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public QueuedEventGroup() { }

	[CompilerGenerated]
	public LoadingFailedEventResponse get_LoadingFailedEvent() { }

	[CompilerGenerated]
	public LoadingFinishedEventResponse get_LoadingFinishedEvent() { }

	[CompilerGenerated]
	public ResponseReceivedResponse get_ResponseReceivedEvent() { }

	[CompilerGenerated]
	public void set_LoadingFailedEvent(LoadingFailedEventResponse value) { }

	[CompilerGenerated]
	public void set_LoadingFinishedEvent(LoadingFinishedEventResponse value) { }

	[CompilerGenerated]
	public void set_ResponseReceivedEvent(ResponseReceivedResponse value) { }

}
