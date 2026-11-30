namespace System.Text.Json.Serialization.Converters;

internal class ImmutableEnumerableOfTConverter : IEnumerableDefaultConverter<TCollection, TElement>
{

	internal virtual bool CanHaveMetadata
	{
		internal get { } //Length: 3
	}

	internal virtual bool SupportsCreateObjectDelegate
	{
		internal get { } //Length: 3
	}

	public ImmutableEnumerableOfTConverter`2() { }

	internal virtual bool get_CanHaveMetadata() { }

	internal virtual bool get_SupportsCreateObjectDelegate() { }

}
