namespace MoonSharp.Interpreter;

internal enum CoroutineState : int
{
	Main = 0,
	NotStarted = 1,
	Suspended = 2,
	ForceSuspended = 3,
	Running = 4,
	Dead = 5,
}
