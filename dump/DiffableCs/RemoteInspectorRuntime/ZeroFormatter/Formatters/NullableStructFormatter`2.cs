namespace ZeroFormatter.Formatters;

internal class NullableStructFormatter : Formatter<TTypeResolver, Nullable`1<T>>
{
	private readonly Formatter<TTypeResolver, T> innerFormatter; //Field offset: 0x0

	public NullableStructFormatter`2(Formatter<TTypeResolver, T> innerFormatter) { }

	public virtual Nullable<T> Deserialize(ref Byte[] bytes, int offset, DirtyTracker tracker, out int byteSize) { }

	public virtual Nullable<Int32> GetLength() { }

	public virtual int Serialize(ref Byte[] bytes, int offset, Nullable<T> value) { }

}
