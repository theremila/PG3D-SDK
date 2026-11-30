namespace Newtonsoft.Json.Converters;

[Nullable(0)]
[NullableContext(1)]
internal class BinaryConverter : JsonConverter
{
	[Nullable(2)]
	private static ReflectionObject _reflectionObject; //Field offset: 0x0

	public BinaryConverter() { }

	public virtual bool CanConvert(Type objectType) { }

	private static void EnsureReflectionObject(Type t) { }

	private Byte[] GetByteArray(object value) { }

	private Byte[] ReadByteArray(JsonReader reader) { }

	public virtual object ReadJson(JsonReader reader, Type objectType, object existingValue, JsonSerializer serializer) { }

	public virtual void WriteJson(JsonWriter writer, object value, JsonSerializer serializer) { }

}
