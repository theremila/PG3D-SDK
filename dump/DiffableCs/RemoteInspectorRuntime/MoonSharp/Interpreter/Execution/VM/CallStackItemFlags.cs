namespace MoonSharp.Interpreter.Execution.VM;

[Flags]
internal enum CallStackItemFlags : int
{
	None = 0,
	EntryPoint = 1,
	ResumeEntryPoint = 3,
	CallEntryPoint = 5,
	TailCall = 16,
	MethodCall = 32,
}
