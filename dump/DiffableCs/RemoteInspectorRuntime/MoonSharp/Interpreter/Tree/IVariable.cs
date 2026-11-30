namespace MoonSharp.Interpreter.Tree;

internal interface IVariable
{

	public void CompileAssignment(ByteCode bc, int stackofs, int tupleidx) { }

}
