namespace ZeroFormatter.Formatters;

internal class Int16Formatter : Formatter<TTypeResolver, Int16>
{

	public virtual bool NoUseDirtyTracker
	{
		 get { } //Length: 3
	}

	public Int16Formatter`1() { }

	public virtual short Deserialize(ref Byte[] bytes, int offset, DirtyTracker tracker, out int byteSize) { }

	public virtual bool get_NoUseDirtyTracker() { }

	public virtual Nullable<Int32> GetLength() { }

	public virtual int Serialize(ref Byte[] bytes, int offset, short value) { }

}
