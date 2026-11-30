namespace ZeroFormatter.Formatters;

internal class SByteArrayFormatter : Formatter<TTypeResolver, SByte[]>
{

	public virtual bool NoUseDirtyTracker
	{
		 get { } //Length: 3
	}

	public SByteArrayFormatter`1() { }

	public virtual SByte[] Deserialize(ref Byte[] bytes, int offset, DirtyTracker tracker, out int byteSize) { }

	public virtual bool get_NoUseDirtyTracker() { }

	public virtual Nullable<Int32> GetLength() { }

	public virtual int Serialize(ref Byte[] bytes, int offset, SByte[] value) { }

}
