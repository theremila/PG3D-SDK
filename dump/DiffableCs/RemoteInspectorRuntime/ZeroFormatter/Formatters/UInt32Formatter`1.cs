namespace ZeroFormatter.Formatters;

internal class UInt32Formatter : Formatter<TTypeResolver, UInt32>
{

	public virtual bool NoUseDirtyTracker
	{
		 get { } //Length: 3
	}

	public UInt32Formatter`1() { }

	public virtual uint Deserialize(ref Byte[] bytes, int offset, DirtyTracker tracker, out int byteSize) { }

	public virtual bool get_NoUseDirtyTracker() { }

	public virtual Nullable<Int32> GetLength() { }

	public virtual int Serialize(ref Byte[] bytes, int offset, uint value) { }

}
