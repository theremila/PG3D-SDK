namespace ZeroFormatter.Segments;

internal class GroupingSegment : IGrouping<TKey, TElement>, IEnumerable<TElement>, IEnumerable, IList<TElement>, ICollection<TElement>, IZeroFormatterSegment
{
	internal TKey key; //Field offset: 0x0
	internal int hashCode; //Field offset: 0x0
	internal IList<TElement> elements; //Field offset: 0x0
	internal DirtyTracker tracker; //Field offset: 0x0
	private ArraySegment<Byte> originalBytes; //Field offset: 0x0

	public override TKey Key
	{
		 get { } //Length: 168
	}

	private override int System.Collections.Generic.ICollection<TElement>.Count
	{
		private get { } //Length: 111
	}

	private override bool System.Collections.Generic.ICollection<TElement>.IsReadOnly
	{
		private get { } //Length: 3
	}

	private override TElement System.Collections.Generic.IList<TElement>.Item
	{
		private get { } //Length: 528
		private set { } //Length: 57
	}

	private GroupingSegment`3() { }

	internal GroupingSegment`3(TKey key, int hashCode) { }

	internal void Add(TElement element) { }

	public override bool CanDirectCopy() { }

	internal static GroupingSegment<TTypeResolver, TKey, TElement> Create(DirtyTracker tracker, Byte[] bytes, int offset, out int byteSize) { }

	public override TKey get_Key() { }

	public override ArraySegment<Byte> GetBufferReference() { }

	public override IEnumerator<TElement> GetEnumerator() { }

	public override int Serialize(ref Byte[] bytes, int offset) { }

	private override void System.Collections.Generic.ICollection<TElement>.Add(TElement item) { }

	private override void System.Collections.Generic.ICollection<TElement>.Clear() { }

	private override bool System.Collections.Generic.ICollection<TElement>.Contains(TElement item) { }

	private override void System.Collections.Generic.ICollection<TElement>.CopyTo(TElement[] array, int arrayIndex) { }

	private override int System.Collections.Generic.ICollection<TElement>.get_Count() { }

	private override bool System.Collections.Generic.ICollection<TElement>.get_IsReadOnly() { }

	private override bool System.Collections.Generic.ICollection<TElement>.Remove(TElement item) { }

	private override TElement System.Collections.Generic.IList<TElement>.get_Item(int index) { }

	private override int System.Collections.Generic.IList<TElement>.IndexOf(TElement item) { }

	private override void System.Collections.Generic.IList<TElement>.Insert(int index, TElement item) { }

	private override void System.Collections.Generic.IList<TElement>.RemoveAt(int index) { }

	private override void System.Collections.Generic.IList<TElement>.set_Item(int index, TElement value) { }

	private override IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

}
