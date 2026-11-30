namespace ZeroFormatter.Formatters;

internal class UInt64Formatter : Formatter<TTypeResolver, UInt64>
{

	public virtual bool NoUseDirtyTracker
	{
		 get { } //Length: 3
	}

	public UInt64Formatter`1() { }

	public virtual ulong Deserialize(ref Byte[] bytes, int offset, DirtyTracker tracker, out int byteSize) { }

	public virtual bool get_NoUseDirtyTracker() { }

	public virtual Nullable<Int32> GetLength() { }

	public virtual int Serialize(ref Byte[] bytes, int offset, ulong value) { }

}
