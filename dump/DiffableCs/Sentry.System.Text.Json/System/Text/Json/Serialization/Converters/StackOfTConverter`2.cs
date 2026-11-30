namespace System.Text.Json.Serialization.Converters;

internal sealed class StackOfTConverter : IEnumerableDefaultConverter<TCollection, TElement>
{

	internal virtual bool CanPopulate
	{
		internal get { } //Length: 3
	}

	public StackOfTConverter`2() { }

	internal virtual bool get_CanPopulate() { }

}
