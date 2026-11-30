namespace System.Text.Json.Serialization.Converters;

internal sealed class ConcurrentStackOfTConverter : IEnumerableDefaultConverter<TCollection, TElement>
{

	internal virtual bool CanPopulate
	{
		internal get { } //Length: 3
	}

	public ConcurrentStackOfTConverter`2() { }

	internal virtual bool get_CanPopulate() { }

}
