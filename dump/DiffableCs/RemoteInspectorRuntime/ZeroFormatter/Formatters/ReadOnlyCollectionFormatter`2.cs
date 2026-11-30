namespace ZeroFormatter.Formatters;

internal class ReadOnlyCollectionFormatter : Formatter<TTypeResolver, ReadOnlyCollection`1<T>>
{
	private readonly Formatter<TTypeResolver, T> formatter; //Field offset: 0x0
	private readonly Nullable<Int32> formatterLength; //Field offset: 0x0

	public ReadOnlyCollectionFormatter`2() { }

	public virtual ReadOnlyCollection<T> Deserialize(ref Byte[] bytes, int offset, DirtyTracker tracker, out int byteSize) { }

	public virtual Nullable<Int32> GetLength() { }

	public virtual int Serialize(ref Byte[] bytes, int offset, ReadOnlyCollection<T> value) { }

}
