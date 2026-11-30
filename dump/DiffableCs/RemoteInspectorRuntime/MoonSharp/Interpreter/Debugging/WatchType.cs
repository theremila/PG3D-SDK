namespace MoonSharp.Interpreter.Debugging;

internal enum WatchType : int
{
	Watches = 0,
	VStack = 1,
	CallStack = 2,
	Coroutines = 3,
	Locals = 4,
	Threads = 5,
	MaxValue = 6,
}
