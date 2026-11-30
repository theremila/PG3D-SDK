namespace System.Text.Json.Serialization.Converters;

internal sealed class IReadOnlyDictionaryOfTKeyTValueConverter : DictionaryDefaultConverter<TDictionary, TKey, TValue>
{
	private readonly bool _isDeserializable; //Field offset: 0x0

	internal virtual bool SupportsCreateObjectDelegate
	{
		internal get { } //Length: 3
	}

	public IReadOnlyDictionaryOfTKeyTValueConverter`3() { }

	internal virtual bool get_SupportsCreateObjectDelegate() { }

}
