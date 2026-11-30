namespace ZeroFormatter.Formatters;

internal class ByteFormatter : Formatter<TTypeResolver, Byte>
{

	public virtual bool NoUseDirtyTracker
	{
		 get { } //Length: 3
	}

	public ByteFormatter`1() { }

	public virtual byte Deserialize(ref Byte[] bytes, int offset, DirtyTracker tracker, out int byteSize) { }

	public virtual bool get_NoUseDirtyTracker() { }

	public virtual Nullable<Int32> GetLength() { }

	public virtual int Serialize(ref Byte[] bytes, int offset, byte value) { }

}
