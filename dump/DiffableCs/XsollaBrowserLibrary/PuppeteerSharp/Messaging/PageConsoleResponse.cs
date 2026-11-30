namespace PuppeteerSharp.Messaging;

internal class PageConsoleResponse
{
	[CompilerGenerated]
	private ConsoleType <Type>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private RemoteObject[] <Args>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private int <ExecutionContextId>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private StackTrace <StackTrace>k__BackingField; //Field offset: 0x28

	public RemoteObject[] Args
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public int ExecutionContextId
	{
		[CompilerGenerated]
		 get { } //Length: 4
	}

	public StackTrace StackTrace
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public ConsoleType Type
	{
		[CompilerGenerated]
		 get { } //Length: 4
	}

	[CompilerGenerated]
	public RemoteObject[] get_Args() { }

	[CompilerGenerated]
	public int get_ExecutionContextId() { }

	[CompilerGenerated]
	public StackTrace get_StackTrace() { }

	[CompilerGenerated]
	public ConsoleType get_Type() { }

}
