namespace MoonSharp.Interpreter.Serialization.Json;

[Extension]
internal static class JsonTableConverter
{

	private static void AssertToken(Lexer L, TokenType type) { }

	private static string EscapeString(string s) { }

	private static bool IsValueJsonCompatible(DynValue value) { }

	public static Table JsonToTable(string json, Script script = null) { }

	public static string ObjectToJson(object obj) { }

	private static Table ParseJsonArray(Lexer L, Script script) { }

	private static Table ParseJsonObject(Lexer L, Script script) { }

	private static DynValue ParseJsonValue(Lexer L, Script script) { }

	[Extension]
	public static string TableToJson(Table table) { }

	private static void TableToJson(StringBuilder sb, Table table) { }

	private static void ValueToJson(StringBuilder sb, DynValue value) { }

}
