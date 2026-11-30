namespace ZeroFormatter;

[Extension]
internal static class LazyCollectionExtensions
{
	[DefaultMember("Item")]
	public class DelegateDictionary : IDictionary<TKey, TValue>, ICollection<KeyValuePair`2<TKey, TValue>>, IEnumerable<KeyValuePair`2<TKey, TValue>>, IEnumerable, ILazyDictionary<TKey, TValue>
	{
		private readonly IDictionary<TKey, TValue> dictionary; //Field offset: 0x0

		public override int Count
		{
			 get { } //Length: 70
		}

		public override bool IsReadOnly
		{
			 get { } //Length: 73
		}

		public override TValue Item
		{
			 get { } //Length: 313
			 set { } //Length: 382
		}

		public override ICollection<TKey> Keys
		{
			 get { } //Length: 72
		}

		public override ICollection<TValue> Values
		{
			 get { } //Length: 72
		}

		public DelegateDictionary`2(IDictionary<TKey, TValue> dictionary) { }

		public override void Add(KeyValuePair<TKey, TValue> item) { }

		public override void Add(TKey key, TValue value) { }

		public override void Clear() { }

		public override bool Contains(KeyValuePair<TKey, TValue> item) { }

		public override bool ContainsKey(TKey key) { }

		public override void CopyTo(KeyValuePair<TKey, TValue>[] array, int arrayIndex) { }

		public override int get_Count() { }

		public override bool get_IsReadOnly() { }

		public override TValue get_Item(TKey key) { }

		public override ICollection<TKey> get_Keys() { }

		public override ICollection<TValue> get_Values() { }

		public override IEnumerator<KeyValuePair`2<TKey, TValue>> GetEnumerator() { }

		public override bool Remove(KeyValuePair<TKey, TValue> item) { }

		public override bool Remove(TKey key) { }

		public override void set_Item(TKey key, TValue value) { }

		private override IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

		public override bool TryGetValue(TKey key, out TValue value) { }

	}

	[DefaultMember("Item")]
	public class DelegateLookup : ILookup<TKey, TElement>, IEnumerable<IGrouping`2<TKey, TElement>>, IEnumerable, ILazyLookup<TKey, TElement>
	{
		private readonly ILookup<TKey, TElement> lookup; //Field offset: 0x0

		public override int Count
		{
			 get { } //Length: 69
		}

		public override IEnumerable<TElement> Item
		{
			 get { } //Length: 356
		}

		public DelegateLookup`2(ILookup<TKey, TElement> lookup) { }

		public override bool Contains(TKey key) { }

		public override int get_Count() { }

		public override IEnumerable<TElement> get_Item(TKey key) { }

		public override IEnumerator<IGrouping`2<TKey, TElement>> GetEnumerator() { }

		private override IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

	}


	[Extension]
	public static ILazyDictionary<TKey, TValue> AsLazyDictionary(IDictionary<TKey, TValue> dict) { }

	[Extension]
	public static ILazyLookup<TKey, TElement> AsLazyLookup(ILookup<TKey, TElement> lookup) { }

}
