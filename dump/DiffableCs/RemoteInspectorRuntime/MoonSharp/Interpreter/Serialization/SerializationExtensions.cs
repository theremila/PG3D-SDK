namespace MoonSharp.Interpreter.Serialization;

[Extension]
internal static class SerializationExtensions
{
	private static HashSet<String> LUAKEYWORDS; //Field offset: 0x0

	private static SerializationExtensions() { }

	private static string EscapeString(string s) { }

	private static bool IsStringIdentifierValid(DynValue dynValue) { }

	[Extension]
	public static string Serialize(Table table, bool prefixReturn = false, int tabs = 0) { }

	[Extension]
	public static string SerializeValue(DynValue dynValue, int tabs = 0) { }

}
