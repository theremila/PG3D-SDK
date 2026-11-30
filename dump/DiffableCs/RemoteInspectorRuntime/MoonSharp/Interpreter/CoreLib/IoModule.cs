namespace MoonSharp.Interpreter.CoreLib;

[MoonSharpModule(Namespace = "io")]
internal class IoModule
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<DynValue, DynValue> <>9__14_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal DynValue <lines>b__14_0(DynValue s) { }

	}


	private static DynValue __index_callback(ScriptExecutionContext executionContext, CallbackArguments args) { }

	public IoModule() { }

	[MoonSharpModuleMethod]
	public static DynValue close(ScriptExecutionContext executionContext, CallbackArguments args) { }

	[MoonSharpModuleMethod]
	public static DynValue flush(ScriptExecutionContext executionContext, CallbackArguments args) { }

	private static FileUserDataBase GetDefaultFile(ScriptExecutionContext executionContext, StandardFileType file) { }

	private static DynValue GetStandardFile(Script S, StandardFileType file) { }

	private static Encoding GetUTF8Encoding() { }

	private static DynValue HandleDefaultStreamSetter(ScriptExecutionContext executionContext, CallbackArguments args, StandardFileType defaultFiles) { }

	[MoonSharpModuleMethod]
	public static DynValue input(ScriptExecutionContext executionContext, CallbackArguments args) { }

	public static string IoExceptionToLuaMessage(Exception ex, string filename) { }

	[MoonSharpModuleMethod]
	public static DynValue lines(ScriptExecutionContext executionContext, CallbackArguments args) { }

	public static void MoonSharpInit(Table globalTable, Table ioTable) { }

	[MoonSharpModuleMethod]
	public static DynValue open(ScriptExecutionContext executionContext, CallbackArguments args) { }

	private static FileUserDataBase Open(ScriptExecutionContext executionContext, string filename, Encoding encoding, string mode) { }

	[MoonSharpModuleMethod]
	public static DynValue output(ScriptExecutionContext executionContext, CallbackArguments args) { }

	[MoonSharpModuleMethod]
	public static DynValue read(ScriptExecutionContext executionContext, CallbackArguments args) { }

	public static void SetDefaultFile(Script script, StandardFileType file, Stream stream) { }

	internal static void SetDefaultFile(Script script, StandardFileType file, FileUserDataBase fileHandle) { }

	private static void SetDefaultFile(ScriptExecutionContext executionContext, StandardFileType file, FileUserDataBase fileHandle) { }

	private static void SetStandardFile(Script S, StandardFileType file, Stream optionsStream) { }

	[MoonSharpModuleMethod]
	public static DynValue tmpfile(ScriptExecutionContext executionContext, CallbackArguments args) { }

	[MoonSharpModuleMethod]
	public static DynValue type(ScriptExecutionContext executionContext, CallbackArguments args) { }

	[MoonSharpModuleMethod]
	public static DynValue write(ScriptExecutionContext executionContext, CallbackArguments args) { }

}
