namespace MoonSharp.Interpreter.Tree;

internal class Loop : ILoop
{
	public RuntimeScopeBlock Scope; //Field offset: 0x10
	public List<Instruction> BreakJumps; //Field offset: 0x18

	public Loop() { }

	public override void CompileBreak(ByteCode bc) { }

	public override bool IsBoundary() { }

}
