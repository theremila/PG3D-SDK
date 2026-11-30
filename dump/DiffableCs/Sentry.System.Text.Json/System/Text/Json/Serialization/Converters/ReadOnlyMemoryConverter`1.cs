namespace System.Text.Json.Serialization.Converters;

internal sealed class ReadOnlyMemoryConverter : JsonCollectionConverter<ReadOnlyMemory`1<T>, T>
{

	internal virtual bool CanHaveMetadata
	{
		internal get { } //Length: 3
	}

	public virtual bool HandleNull
	{
		 get { } //Length: 3
	}

	public ReadOnlyMemoryConverter`1() { }

	internal virtual bool get_CanHaveMetadata() { }

	public virtual bool get_HandleNull() { }

	protected virtual bool OnWriteResume(Utf8JsonWriter writer, ReadOnlyMemory<T> value, JsonSerializerOptions options, ref WriteStack state) { }

	internal static bool OnWriteResume(Utf8JsonWriter writer, ReadOnlySpan<T> value, JsonSerializerOptions options, ref WriteStack state) { }

}
