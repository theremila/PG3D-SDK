namespace MoonSharp.Interpreter.Tree;

internal static class LexerUtils
{

	public static string AdjustLuaLongString(string str) { }

	public static bool CharIsDigit(char c) { }

	public static bool CharIsHexDigit(char c) { }

	private static string ConvertUtf32ToChar(int i) { }

	public static int HexDigit2Value(char c) { }

	public static double ParseHexFloat(Token T) { }

	public static double ParseHexInteger(Token T) { }

	public static double ParseNumber(Token T) { }

	public static string ReadHexProgressive(string s, ref double d, out int digits) { }

	public static string UnescapeLuaString(Token token, string str) { }

}
