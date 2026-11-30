namespace MoonSharp.Interpreter.Execution;

internal class ClosureContext : List<DynValue>
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<SymbolRef, String> <>9__4_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal string <.ctor>b__4_0(SymbolRef s) { }

	}

	[CompilerGenerated]
	private String[] <Symbols>k__BackingField; //Field offset: 0x28

	public private String[] Symbols
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	internal ClosureContext(SymbolRef[] symbols, IEnumerable<DynValue> values) { }

	internal ClosureContext() { }

	[CompilerGenerated]
	public String[] get_Symbols() { }

	[CompilerGenerated]
	private void set_Symbols(String[] value) { }

}
