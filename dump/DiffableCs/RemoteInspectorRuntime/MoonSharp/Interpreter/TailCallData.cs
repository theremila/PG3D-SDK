namespace MoonSharp.Interpreter;

internal class TailCallData
{
	[CompilerGenerated]
	private DynValue <Function>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private DynValue[] <Args>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private CallbackFunction <Continuation>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private CallbackFunction <ErrorHandler>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private DynValue <ErrorHandlerBeforeUnwind>k__BackingField; //Field offset: 0x30

	public DynValue[] Args
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public CallbackFunction Continuation
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public CallbackFunction ErrorHandler
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public DynValue ErrorHandlerBeforeUnwind
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public DynValue Function
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public TailCallData() { }

	[CompilerGenerated]
	public DynValue[] get_Args() { }

	[CompilerGenerated]
	public CallbackFunction get_Continuation() { }

	[CompilerGenerated]
	public CallbackFunction get_ErrorHandler() { }

	[CompilerGenerated]
	public DynValue get_ErrorHandlerBeforeUnwind() { }

	[CompilerGenerated]
	public DynValue get_Function() { }

	[CompilerGenerated]
	public void set_Args(DynValue[] value) { }

	[CompilerGenerated]
	public void set_Continuation(CallbackFunction value) { }

	[CompilerGenerated]
	public void set_ErrorHandler(CallbackFunction value) { }

	[CompilerGenerated]
	public void set_ErrorHandlerBeforeUnwind(DynValue value) { }

	[CompilerGenerated]
	public void set_Function(DynValue value) { }

}
