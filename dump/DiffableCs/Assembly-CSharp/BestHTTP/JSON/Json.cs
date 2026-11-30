namespace BestHTTP.JSON;

public class Json
{
	private const int TOKEN_NONE; //Field offset: 0x0
	private const int TOKEN_CURLY_OPEN; //Field offset: 0x0
	private const int TOKEN_CURLY_CLOSE; //Field offset: 0x0
	private const int TOKEN_SQUARED_OPEN; //Field offset: 0x0
	private const int TOKEN_SQUARED_CLOSE; //Field offset: 0x0
	private const int TOKEN_COLON; //Field offset: 0x0
	private const int TOKEN_COMMA; //Field offset: 0x0
	private const int TOKEN_STRING; //Field offset: 0x0
	private const int TOKEN_NUMBER; //Field offset: 0x0
	private const int TOKEN_TRUE; //Field offset: 0x0
	private const int TOKEN_FALSE; //Field offset: 0x0
	private const int TOKEN_NULL; //Field offset: 0x0
	private const int BUILDER_CAPACITY; //Field offset: 0x0

	public Json() { }

	public static object Decode(string json) { }

	public static object Decode(string json, ref bool success) { }

	protected static void EatWhitespace(Char[] json, ref int index) { }

	public static string Encode(object json) { }

	protected static int GetLastIndexOfNumber(Char[] json, int index) { }

	protected static int LookAhead(Char[] json, int index) { }

	protected static int NextToken(Char[] json, ref int index) { }

	protected static List<Object> ParseArray(Char[] json, ref int index, ref bool success) { }

	protected static double ParseNumber(Char[] json, ref int index, ref bool success) { }

	protected static Dictionary<String, Object> ParseObject(Char[] json, ref int index, ref bool success) { }

	protected static string ParseString(Char[] json, ref int index, ref bool success) { }

	protected static object ParseValue(Char[] json, ref int index, ref bool success) { }

	protected static bool SerializeArray(IList anArray, StringBuilder builder) { }

	protected static bool SerializeNumber(double number, StringBuilder builder) { }

	protected static bool SerializeObject(IDictionary anObject, StringBuilder builder) { }

	protected static bool SerializeString(string aString, StringBuilder builder) { }

	protected static bool SerializeValue(object value, StringBuilder builder) { }

}
