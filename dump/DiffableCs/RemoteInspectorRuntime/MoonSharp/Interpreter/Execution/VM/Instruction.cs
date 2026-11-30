namespace MoonSharp.Interpreter.Execution.VM;

internal class Instruction
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<SymbolRef, String> <>9__9_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal string <ToString>b__9_0(SymbolRef s) { }

	}

	internal OpCode OpCode; //Field offset: 0x10
	internal SymbolRef Symbol; //Field offset: 0x18
	internal SymbolRef[] SymbolList; //Field offset: 0x20
	internal string Name; //Field offset: 0x28
	internal DynValue Value; //Field offset: 0x30
	internal int NumVal; //Field offset: 0x38
	internal int NumVal2; //Field offset: 0x3C
	internal SourceRef SourceCodeRef; //Field offset: 0x40

	internal Instruction(SourceRef sourceref) { }

	private void DumpValue(BinaryWriter wr, DynValue value) { }

	private string GenSpaces() { }

	internal void GetSymbolReferences(out SymbolRef[] symbolList, out SymbolRef symbol) { }

	private string PurifyFromNewLines(DynValue Value) { }

	internal static Instruction ReadBinary(SourceRef chunkRef, BinaryReader rd, int baseAddress, Table envTable, SymbolRef[] deserializedSymbols) { }

	private static SymbolRef ReadSymbol(BinaryReader rd, SymbolRef[] deserializedSymbols) { }

	private static DynValue ReadValue(BinaryReader rd, Table envTable) { }

	public virtual string ToString() { }

	internal void WriteBinary(BinaryWriter wr, int baseAddress, Dictionary<SymbolRef, Int32> symbolMap) { }

	private static void WriteSymbol(BinaryWriter wr, SymbolRef symbolRef, Dictionary<SymbolRef, Int32> symbolMap) { }

}
