namespace ZeroFormatter.Formatters;

internal class UInt64ArrayFormatter : Formatter<TTypeResolver, UInt64[]>
{

	public virtual bool NoUseDirtyTracker
	{
		 get { } //Length: 3
	}

	public UInt64ArrayFormatter`1() { }

	public virtual UInt64[] Deserialize(ref Byte[] bytes, int offset, DirtyTracker tracker, out int byteSize) { }

	public virtual bool get_NoUseDirtyTracker() { }

	public virtual Nullable<Int32> GetLength() { }

	public virtual int Serialize(ref Byte[] bytes, int offset, UInt64[] value) { }

}
