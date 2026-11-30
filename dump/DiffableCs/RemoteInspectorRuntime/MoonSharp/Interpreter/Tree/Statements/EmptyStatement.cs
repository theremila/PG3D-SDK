namespace MoonSharp.Interpreter.Tree.Statements;

internal class EmptyStatement : Statement
{

	public EmptyStatement(ScriptLoadingContext lcontext) { }

	public virtual void Compile(ByteCode bc) { }

}
