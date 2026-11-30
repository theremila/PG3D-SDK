namespace ZeroFormatter.Formatters;

internal class ByteArrayFormatter : Formatter<TTypeResolver, Byte[]>
{

	public virtual bool NoUseDirtyTracker
	{
		 get { } //Length: 3
	}

	public ByteArrayFormatter`1() { }

	public virtual Byte[] Deserialize(ref Byte[] bytes, int offset, DirtyTracker tracker, out int byteSize) { }

	public virtual bool get_NoUseDirtyTracker() { }

	public virtual Nullable<Int32> GetLength() { }

	public virtual int Serialize(ref Byte[] bytes, int offset, Byte[] value) { }

}
