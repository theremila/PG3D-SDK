namespace ZeroFormatter.Formatters;

internal class Int64Formatter : Formatter<TTypeResolver, Int64>
{

	public virtual bool NoUseDirtyTracker
	{
		 get { } //Length: 3
	}

	public Int64Formatter`1() { }

	public virtual long Deserialize(ref Byte[] bytes, int offset, DirtyTracker tracker, out int byteSize) { }

	public virtual bool get_NoUseDirtyTracker() { }

	public virtual Nullable<Int32> GetLength() { }

	public virtual int Serialize(ref Byte[] bytes, int offset, long value) { }

}
