namespace MoonSharp.Interpreter.Interop.Converters;

internal static class StringConversions
{
	public enum StringSubtype : int
	{
		None = 0,
		String = 1,
		StringBuilder = 2,
		Char = 3,
	}


	internal static object ConvertString(StringSubtype stringSubType, string str, Type desiredType, DataType dataType) { }

	internal static StringSubtype GetStringSubtype(Type desiredType) { }

}
