namespace MoonSharp.Interpreter.CoreLib;

[MoonSharpModule]
internal class LoadModule
{
	[MoonSharpModuleMethod]
	public const string require = "
function(modulename)
	if (package == nil) then package = { }; end
	if (package.loaded == nil) then package.loaded = { }; end

	local m = package.loaded[modulename];

	if (m ~= nil) then
		return m;
	end

	local func = __require_clr_impl(modulename);

	local res = func(modulename);

	if (res == nil) then
		res = true;
	end

	package.loaded[modulename] = res;

	return res;
end"; //Field offset: 0x0

	[MoonSharpModuleMethod]
	public static DynValue __require_clr_impl(ScriptExecutionContext executionContext, CallbackArguments args) { }

	public LoadModule() { }

	[MoonSharpModuleMethod]
	public static DynValue dofile(ScriptExecutionContext executionContext, CallbackArguments args) { }

	private static Table GetSafeDefaultEnv(ScriptExecutionContext executionContext) { }

	[MoonSharpModuleMethod]
	public static DynValue load(ScriptExecutionContext executionContext, CallbackArguments args) { }

	public static DynValue load_impl(ScriptExecutionContext executionContext, CallbackArguments args, Table defaultEnv) { }

	[MoonSharpModuleMethod]
	public static DynValue loadfile(ScriptExecutionContext executionContext, CallbackArguments args) { }

	private static DynValue loadfile_impl(ScriptExecutionContext executionContext, CallbackArguments args, Table defaultEnv) { }

	[MoonSharpModuleMethod]
	public static DynValue loadfilesafe(ScriptExecutionContext executionContext, CallbackArguments args) { }

	[MoonSharpModuleMethod]
	public static DynValue loadsafe(ScriptExecutionContext executionContext, CallbackArguments args) { }

	public static void MoonSharpInit(Table globalTable, Table ioTable) { }

}
