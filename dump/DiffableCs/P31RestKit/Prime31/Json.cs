namespace Prime31;

public class Json
{
	public class Serializer
	{
		private StringBuilder _builder; //Field offset: 0x10

		private Serializer() { }

		public static string serialize(object obj) { }

		private void serializeClass(object value) { }

		private void serializeDictionary(Dictionary<String, Object> dict) { }

		private void serializeIDictionary(IDictionary dict) { }

		private void serializeIList(IList anArray) { }

		private void serializeObject(object value) { }

		private void serializeString(string str) { }

	}

	public static bool useSimpleJson; //Field offset: 0x0

	private static Json() { }

	public static string encode(object obj) { }

}
