namespace ZeroFormatter.Formatters;

internal class UInt16Formatter : Formatter<TTypeResolver, UInt16>
{

	public virtual bool NoUseDirtyTracker
	{
		 get { } //Length: 3
	}

	public UInt16Formatter`1() { }

	public virtual ushort Deserialize(ref Byte[] bytes, int offset, DirtyTracker tracker, out int byteSize) { }

	public virtual bool get_NoUseDirtyTracker() { }

	public virtual Nullable<Int32> GetLength() { }

	public virtual int Serialize(ref Byte[] bytes, int offset, ushort value) { }

}
