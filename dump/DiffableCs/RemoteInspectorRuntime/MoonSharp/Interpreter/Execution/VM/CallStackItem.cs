namespace MoonSharp.Interpreter.Execution.VM;

internal class CallStackItem
{
	public int Debug_EntryPoint; //Field offset: 0x10
	public SymbolRef[] Debug_Symbols; //Field offset: 0x18
	public SourceRef CallingSourceRef; //Field offset: 0x20
	public CallbackFunction ClrFunction; //Field offset: 0x28
	public CallbackFunction Continuation; //Field offset: 0x30
	public CallbackFunction ErrorHandler; //Field offset: 0x38
	public DynValue ErrorHandlerBeforeUnwind; //Field offset: 0x40
	public int BasePointer; //Field offset: 0x48
	public int ReturnAddress; //Field offset: 0x4C
	public DynValue[] LocalScope; //Field offset: 0x50
	public ClosureContext ClosureScope; //Field offset: 0x58
	public CallStackItemFlags Flags; //Field offset: 0x60

	public CallStackItem() { }

}
