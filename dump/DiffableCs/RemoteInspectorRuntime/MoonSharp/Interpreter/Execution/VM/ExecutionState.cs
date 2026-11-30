namespace MoonSharp.Interpreter.Execution.VM;

internal sealed class ExecutionState
{
	public FastStack<DynValue> ValueStack; //Field offset: 0x10
	public FastStack<CallStackItem> ExecutionStack; //Field offset: 0x18
	public int InstructionPtr; //Field offset: 0x20
	public CoroutineState State; //Field offset: 0x24

	public ExecutionState() { }

}
