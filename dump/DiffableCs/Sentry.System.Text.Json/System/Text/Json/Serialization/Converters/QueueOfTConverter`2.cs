namespace System.Text.Json.Serialization.Converters;

internal sealed class QueueOfTConverter : IEnumerableDefaultConverter<TCollection, TElement>
{

	internal virtual bool CanPopulate
	{
		internal get { } //Length: 3
	}

	public QueueOfTConverter`2() { }

	internal virtual bool get_CanPopulate() { }

}
