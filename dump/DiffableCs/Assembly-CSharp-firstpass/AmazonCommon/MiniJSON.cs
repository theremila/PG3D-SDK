namespace AmazonCommon;

public class MiniJSON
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
	protected static int lastErrorIndex; //Field offset: 0x0
	protected static string lastDecode; //Field offset: 0x8

	private static MiniJSON() { }

	public MiniJSON() { }

	protected static void eatWhitespace(Char[] json, ref int index) { }

	public static int getLastErrorIndex() { }

	public static string getLastErrorSnippet() { }

	protected static int getLastIndexOfNumber(Char[] json, int index) { }

	public static object jsonDecode(string json) { }

	public static string jsonEncode(object json) { }

	public static bool lastDecodeSuccessful() { }

	protected static int lookAhead(Char[] json, int index) { }

	protected static int nextToken(Char[] json, ref int index) { }

	protected static ArrayList parseArray(Char[] json, ref int index) { }

	protected static double parseNumber(Char[] json, ref int index) { }

	protected static Hashtable parseObject(Char[] json, ref int index) { }

	protected static string parseString(Char[] json, ref int index) { }

	protected static object parseValue(Char[] json, ref int index, ref bool success) { }

	protected static bool serializeArray(ArrayList anArray, StringBuilder builder) { }

	protected static bool serializeDictionary(Dictionary<String, String> dict, StringBuilder builder) { }

	protected static bool serializeDictionary(Dictionary<String, Double> dict, StringBuilder builder) { }

	protected static void serializeNumber(double number, StringBuilder builder) { }

	protected static bool serializeObject(Hashtable anObject, StringBuilder builder) { }

	protected static bool serializeObjectOrArray(object objectOrArray, StringBuilder builder) { }

	protected static void serializeString(string aString, StringBuilder builder) { }

	protected static bool serializeValue(object value, StringBuilder builder) { }

}
