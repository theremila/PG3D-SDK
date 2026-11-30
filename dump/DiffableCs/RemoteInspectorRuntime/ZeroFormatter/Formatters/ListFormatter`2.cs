namespace ZeroFormatter.Formatters;

[Preserve(AllMembers = True)]
internal class ListFormatter : Formatter<TTypeResolver, IList`1<T>>
{
	private readonly Formatter<TTypeResolver, T> formatter; //Field offset: 0x0

	[Preserve]
	public ListFormatter`2() { }

	public virtual IList<T> Deserialize(ref Byte[] bytes, int offset, DirtyTracker tracker, out int byteSize) { }

	public virtual Nullable<Int32> GetLength() { }

	public virtual int Serialize(ref Byte[] bytes, int offset, IList<T> value) { }

}
