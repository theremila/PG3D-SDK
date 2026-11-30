namespace Prime31;

public class SimpleJson
{
	private static IJsonSerializerStrategy _currentJsonSerializerStrategy; //Field offset: 0x0
	private static PocoJsonSerializerStrategy _pocoJsonSerializerStrategy; //Field offset: 0x8

	public static IJsonSerializerStrategy currentJsonSerializerStrategy
	{
		 get { } //Length: 246
	}

	public static PocoJsonSerializerStrategy pocoJsonSerializerStrategy
	{
		 get { } //Length: 154
	}

	public static string encode(object obj) { }

	public static IJsonSerializerStrategy get_currentJsonSerializerStrategy() { }

	public static PocoJsonSerializerStrategy get_pocoJsonSerializerStrategy() { }

	protected static bool isNumeric(object value) { }

	protected static bool serializeArray(IJsonSerializerStrategy jsonSerializerStrategy, IEnumerable anArray, StringBuilder builder) { }

	protected static bool serializeNumber(object number, StringBuilder builder) { }

	protected static bool serializeObject(IJsonSerializerStrategy jsonSerializerStrategy, IEnumerable keys, IEnumerable values, StringBuilder builder) { }

	protected static bool serializeString(string aString, StringBuilder builder) { }

	protected static bool serializeValue(IJsonSerializerStrategy jsonSerializerStrategy, object value, StringBuilder builder) { }

}
