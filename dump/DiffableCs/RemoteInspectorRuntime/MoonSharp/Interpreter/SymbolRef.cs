namespace MoonSharp.Interpreter;

internal class SymbolRef
{
	private static SymbolRef s_DefaultEnv; //Field offset: 0x0
	internal SymbolRefType i_Type; //Field offset: 0x10
	internal SymbolRef i_Env; //Field offset: 0x18
	internal int i_Index; //Field offset: 0x20
	internal string i_Name; //Field offset: 0x28

	public static SymbolRef DefaultEnv
	{
		 get { } //Length: 78
	}

	public SymbolRef Environment
	{
		 get { } //Length: 5
	}

	public int Index
	{
		 get { } //Length: 4
	}

	public string Name
	{
		 get { } //Length: 5
	}

	public SymbolRefType Type
	{
		 get { } //Length: 4
	}

	private static SymbolRef() { }

	public SymbolRef() { }

	public static SymbolRef get_DefaultEnv() { }

	public SymbolRef get_Environment() { }

	public int get_Index() { }

	public string get_Name() { }

	public SymbolRefType get_Type() { }

	public static SymbolRef Global(string name, SymbolRef envSymbol) { }

	internal static SymbolRef Local(string name, int index) { }

	internal static SymbolRef ReadBinary(BinaryReader br) { }

	internal void ReadBinaryEnv(BinaryReader br, SymbolRef[] symbolRefs) { }

	public virtual string ToString() { }

	internal static SymbolRef Upvalue(string name, int index) { }

	internal void WriteBinary(BinaryWriter bw) { }

	internal void WriteBinaryEnv(BinaryWriter bw, Dictionary<SymbolRef, Int32> symbolMap) { }

}
