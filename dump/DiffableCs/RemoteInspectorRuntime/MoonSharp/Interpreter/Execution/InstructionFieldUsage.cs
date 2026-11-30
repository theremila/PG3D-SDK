namespace MoonSharp.Interpreter.Execution;

[Flags]
internal enum InstructionFieldUsage : int
{
	None = 0,
	Symbol = 1,
	SymbolList = 2,
	Name = 4,
	Value = 8,
	NumVal = 16,
	NumVal2 = 32,
	NumValAsCodeAddress = 32784,
}
