namespace MoonSharp.Interpreter.CoreLib;

[MoonSharpModule(Namespace = "string")]
internal class StringModule
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<Int32, Int32> <>9__4_0; //Field offset: 0x8
		public static Func<Int32, Int32> <>9__5_0; //Field offset: 0x10

		private static <>c() { }

		public <>c() { }

		internal int <byte>b__4_0(int i) { }

		internal int <unicode>b__5_0(int i) { }

	}

	public const string BASE64_DUMP_HEADER; //Field offset: 0x0

	public StringModule() { }

	private static Nullable<Int32> AdjustIndex(string s, DynValue vi, int defval) { }

	[MoonSharpModuleMethod]
	public static DynValue byte(ScriptExecutionContext executionContext, CallbackArguments args) { }

	[MoonSharpModuleMethod]
	public static DynValue char(ScriptExecutionContext executionContext, CallbackArguments args) { }

	[MoonSharpModuleMethod]
	public static DynValue contains(ScriptExecutionContext executionContext, CallbackArguments args) { }

	[MoonSharpModuleMethod]
	public static DynValue dump(ScriptExecutionContext executionContext, CallbackArguments args) { }

	[MoonSharpModuleMethod]
	public static DynValue endsWith(ScriptExecutionContext executionContext, CallbackArguments args) { }

	[MoonSharpModuleMethod]
	public static DynValue find(ScriptExecutionContext executionContext, CallbackArguments args) { }

	[MoonSharpModuleMethod]
	public static DynValue format(ScriptExecutionContext executionContext, CallbackArguments args) { }

	[MoonSharpModuleMethod]
	public static DynValue gmatch(ScriptExecutionContext executionContext, CallbackArguments args) { }

	[MoonSharpModuleMethod]
	public static DynValue gsub(ScriptExecutionContext executionContext, CallbackArguments args) { }

	[MoonSharpModuleMethod]
	public static DynValue len(ScriptExecutionContext executionContext, CallbackArguments args) { }

	[MoonSharpModuleMethod]
	public static DynValue lower(ScriptExecutionContext executionContext, CallbackArguments args) { }

	[MoonSharpModuleMethod]
	public static DynValue match(ScriptExecutionContext executionContext, CallbackArguments args) { }

	public static void MoonSharpInit(Table globalTable, Table stringTable) { }

	private static DynValue PerformByteLike(DynValue vs, DynValue vi, DynValue vj, Func<Int32, Int32> filter) { }

	[MoonSharpModuleMethod]
	public static DynValue rep(ScriptExecutionContext executionContext, CallbackArguments args) { }

	[MoonSharpModuleMethod]
	public static DynValue reverse(ScriptExecutionContext executionContext, CallbackArguments args) { }

	[MoonSharpModuleMethod]
	public static DynValue startsWith(ScriptExecutionContext executionContext, CallbackArguments args) { }

	[MoonSharpModuleMethod]
	public static DynValue sub(ScriptExecutionContext executionContext, CallbackArguments args) { }

	[MoonSharpModuleMethod]
	public static DynValue unicode(ScriptExecutionContext executionContext, CallbackArguments args) { }

	private static int Unicode2Ascii(int i) { }

	[MoonSharpModuleMethod]
	public static DynValue upper(ScriptExecutionContext executionContext, CallbackArguments args) { }

}
