namespace MoonSharp.Interpreter.CoreLib;

[MoonSharpModule(Namespace = "os")]
internal class OsTimeModule
{
	private static DateTime Time0; //Field offset: 0x0
	private static DateTime Epoch; //Field offset: 0x8

	private static OsTimeModule() { }

	public OsTimeModule() { }

	[MoonSharpModuleMethod]
	public static DynValue clock(ScriptExecutionContext executionContext, CallbackArguments args) { }

	[MoonSharpModuleMethod]
	public static DynValue date(ScriptExecutionContext executionContext, CallbackArguments args) { }

	[MoonSharpModuleMethod]
	public static DynValue difftime(ScriptExecutionContext executionContext, CallbackArguments args) { }

	private static DateTime FromUnixTime(double unixtime) { }

	private static Nullable<Int32> GetTimeTableField(Table t, string key) { }

	private static DynValue GetUnixTime(DateTime dateTime, Nullable<DateTime> epoch = null) { }

	private static DateTime ParseTimeTable(Table t) { }

	private static string StrFTime(string format, DateTime d) { }

	[MoonSharpModuleMethod]
	public static DynValue time(ScriptExecutionContext executionContext, CallbackArguments args) { }

}
