namespace MoonSharp.Interpreter.Diagnostics;

internal enum PerformanceCounter : int
{
	AstCreation = 0,
	Compilation = 1,
	Execution = 2,
	AdaptersCompilation = 3,
	LastValue = 4,
}
