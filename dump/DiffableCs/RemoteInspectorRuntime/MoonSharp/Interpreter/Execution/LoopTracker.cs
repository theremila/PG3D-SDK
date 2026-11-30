namespace MoonSharp.Interpreter.Execution;

internal class LoopTracker
{
	public FastStack<ILoop> Loops; //Field offset: 0x10

	public LoopTracker() { }

}
