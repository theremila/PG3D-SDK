namespace ZeroFormatter.Formatters;

internal class InterfaceEnumerableFormatter : Formatter<TTypeResolver, IEnumerable`1<T>>
{
	private readonly Formatter<TTypeResolver, T> formatter; //Field offset: 0x0

	public InterfaceEnumerableFormatter`2() { }

	public virtual IEnumerable<T> Deserialize(ref Byte[] bytes, int offset, DirtyTracker tracker, out int byteSize) { }

	public virtual Nullable<Int32> GetLength() { }

	public virtual int Serialize(ref Byte[] bytes, int offset, IEnumerable<T> value) { }

}
