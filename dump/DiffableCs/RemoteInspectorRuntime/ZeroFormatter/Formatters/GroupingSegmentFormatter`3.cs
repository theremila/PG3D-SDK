namespace ZeroFormatter.Formatters;

[Preserve(AllMembers = True)]
internal class GroupingSegmentFormatter : Formatter<TTypeResolver, GroupingSegment`3<TTypeResolver, TKey, TValue>>
{

	[Preserve]
	public GroupingSegmentFormatter`3() { }

	public virtual GroupingSegment<TTypeResolver, TKey, TValue> Deserialize(ref Byte[] bytes, int offset, DirtyTracker tracker, out int byteSize) { }

	public virtual Nullable<Int32> GetLength() { }

	public virtual int Serialize(ref Byte[] bytes, int offset, GroupingSegment<TTypeResolver, TKey, TValue> value) { }

}
