namespace ZeroFormatter.Formatters;

internal class ArrayFormatter : Formatter<TTypeResolver, T[]>
{
	private readonly Formatter<TTypeResolver, T> formatter; //Field offset: 0x0
	private readonly Nullable<Int32> formatterLength; //Field offset: 0x0

	public virtual bool NoUseDirtyTracker
	{
		 get { } //Length: 42
	}

	public ArrayFormatter`2() { }

	public virtual T[] Deserialize(ref Byte[] bytes, int offset, DirtyTracker tracker, out int byteSize) { }

	public virtual bool get_NoUseDirtyTracker() { }

	public virtual Nullable<Int32> GetLength() { }

	public virtual int Serialize(ref Byte[] bytes, int offset, T[] value) { }

}
