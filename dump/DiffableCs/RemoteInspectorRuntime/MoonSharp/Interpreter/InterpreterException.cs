namespace MoonSharp.Interpreter;

internal class InterpreterException : Exception
{
	[CompilerGenerated]
	private int <InstructionPtr>k__BackingField; //Field offset: 0x90
	[CompilerGenerated]
	private IList<WatchItem> <CallStack>k__BackingField; //Field offset: 0x98
	[CompilerGenerated]
	private string <DecoratedMessage>k__BackingField; //Field offset: 0xA0
	[CompilerGenerated]
	private bool <DoNotDecorateMessage>k__BackingField; //Field offset: 0xA8

	public internal IList<WatchItem> CallStack
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		internal set { } //Length: 19
	}

	public internal string DecoratedMessage
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		internal set { } //Length: 19
	}

	public bool DoNotDecorateMessage
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 7
	}

	public internal int InstructionPtr
	{
		[CompilerGenerated]
		 get { } //Length: 7
		[CompilerGenerated]
		internal set { } //Length: 7
	}

	protected InterpreterException(Exception ex, string message) { }

	protected InterpreterException(Exception ex) { }

	protected InterpreterException(string message) { }

	protected InterpreterException(string format, Object[] args) { }

	internal void DecorateMessage(Script script, SourceRef sref, int ip = -1) { }

	[CompilerGenerated]
	public IList<WatchItem> get_CallStack() { }

	[CompilerGenerated]
	public string get_DecoratedMessage() { }

	[CompilerGenerated]
	public bool get_DoNotDecorateMessage() { }

	[CompilerGenerated]
	public int get_InstructionPtr() { }

	public override void Rethrow() { }

	[CompilerGenerated]
	internal void set_CallStack(IList<WatchItem> value) { }

	[CompilerGenerated]
	internal void set_DecoratedMessage(string value) { }

	[CompilerGenerated]
	public void set_DoNotDecorateMessage(bool value) { }

	[CompilerGenerated]
	internal void set_InstructionPtr(int value) { }

}
