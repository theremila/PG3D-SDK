namespace MoonSharp.Interpreter;

[Extension]
internal static class LuaTypeExtensions
{
	internal const DataType MaxMetaTypes; //Field offset: 0x0
	internal const DataType MaxConvertibleTypes; //Field offset: 0x0

	[Extension]
	public static bool CanHaveTypeMetatables(DataType type) { }

	[Extension]
	public static string ToErrorTypeString(DataType type) { }

	[Extension]
	public static string ToLuaDebuggerString(DataType type) { }

	[Extension]
	public static string ToLuaTypeString(DataType type) { }

}
