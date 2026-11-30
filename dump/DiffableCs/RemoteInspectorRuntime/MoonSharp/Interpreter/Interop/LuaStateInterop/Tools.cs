namespace MoonSharp.Interpreter.Interop.LuaStateInterop;

internal static class Tools
{
	internal static Regex r; //Field offset: 0x0

	private static Tools() { }

	private static string FormatHex(string NativeFormat, bool Alternate, int FieldLength, int FieldPrecision, bool Left2Right, char Padding, object Value) { }

	private static string FormatNumber(string NativeFormat, bool Alternate, int FieldLength, int FieldPrecision, bool Left2Right, bool PositiveSign, bool PositiveSpace, char Padding, object Value) { }

	private static string FormatOct(string NativeFormat, bool Alternate, int FieldLength, int FieldPrecision, bool Left2Right, char Padding, object Value) { }

	public static void fprintf(TextWriter Destination, string Format, Object[] Parameters) { }

	public static bool IsNumericType(object o) { }

	public static bool IsPositive(object Value, bool ZeroIsPositive) { }

	public static string ReplaceMetaChars(string input) { }

	private static string ReplaceMetaCharsMatch(Match m) { }

	public static string sprintf(string Format, Object[] Parameters) { }

	public static object ToInteger(object Value, bool Round) { }

	public static object ToUnsigned(object Value) { }

	public static long UnboxToLong(object Value, bool Round) { }

}
