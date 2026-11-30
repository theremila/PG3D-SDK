namespace ZeroFormatter.Formatters;

internal class UInt32ArrayFormatter : Formatter<TTypeResolver, UInt32[]>
{

	public virtual bool NoUseDirtyTracker
	{
		 get { } //Length: 3
	}

	public UInt32ArrayFormatter`1() { }

	public virtual UInt32[] Deserialize(ref Byte[] bytes, int offset, DirtyTracker tracker, out int byteSize) { }

	public virtual bool get_NoUseDirtyTracker() { }

	public virtual Nullable<Int32> GetLength() { }

	public virtual int Serialize(ref Byte[] bytes, int offset, UInt32[] value) { }

}
