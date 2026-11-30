namespace Prime31;

public class JsonFormatter
{
	private enum JsonContextType : int
	{
		Object = 0,
		Array = 1,
	}

	private bool inDoubleString; //Field offset: 0x10
	private bool inSingleString; //Field offset: 0x11
	private bool inVariableAssignment; //Field offset: 0x12
	private char prevChar; //Field offset: 0x14
	private Stack<JsonContextType> context; //Field offset: 0x18

	public JsonFormatter() { }

	private static void buildIndents(int indents, StringBuilder output) { }

	private bool inString() { }

	public static string prettyPrint(string input) { }

	public string print(string input) { }

}
