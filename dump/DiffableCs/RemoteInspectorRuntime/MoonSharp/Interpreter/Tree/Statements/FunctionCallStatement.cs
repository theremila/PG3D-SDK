namespace MoonSharp.Interpreter.Tree.Statements;

internal class FunctionCallStatement : Statement
{
	private FunctionCallExpression m_FunctionCallExpression; //Field offset: 0x20

	public FunctionCallStatement(ScriptLoadingContext lcontext, FunctionCallExpression functionCallExpression) { }

	public virtual void Compile(ByteCode bc) { }

	private void RemoveBreakpointStop(Instruction instruction) { }

}
