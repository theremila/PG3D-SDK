namespace System.Text.Json.Serialization.Converters;

internal sealed class MemoryByteConverter : JsonConverter<Memory`1<Byte>>
{

	public virtual bool HandleNull
	{
		 get { } //Length: 3
	}

	public MemoryByteConverter() { }

	public virtual bool get_HandleNull() { }

	public virtual void Write(Utf8JsonWriter writer, Memory<Byte> value, JsonSerializerOptions options) { }

}
