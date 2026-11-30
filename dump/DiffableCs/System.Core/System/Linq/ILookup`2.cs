namespace System.Linq;

[DefaultMember("Item")]
public interface ILookup : IEnumerable<IGrouping`2<TKey, TElement>>, IEnumerable
{

	public int Count
	{
		 get { } //Length: 0
	}

	public IEnumerable<TElement> Item
	{
		 get { } //Length: 0
	}

	public bool Contains(TKey key) { }

	public int get_Count() { }

	public IEnumerable<TElement> get_Item(TKey key) { }

}
