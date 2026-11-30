namespace MoonSharp.Interpreter.Execution;

internal interface ILoop
{

	public void CompileBreak(ByteCode bc) { }

	public bool IsBoundary() { }

}
