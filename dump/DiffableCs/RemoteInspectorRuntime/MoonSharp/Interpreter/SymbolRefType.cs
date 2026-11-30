namespace MoonSharp.Interpreter;

internal enum SymbolRefType : int
{
	Local = 0,
	Upvalue = 1,
	Global = 2,
	DefaultEnv = 3,
}
