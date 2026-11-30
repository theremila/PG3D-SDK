namespace ZeroFormatter.Formatters;

internal class NullableUInt32Formatter : Formatter<TTypeResolver, Nullable`1<UInt32>>
{

	public virtual bool NoUseDirtyTracker
	{
		 get { } //Length: 3
	}

	public NullableUInt32Formatter`1() { }

	public virtual Nullable<UInt32> Deserialize(ref Byte[] bytes, int offset, DirtyTracker tracker, out int byteSize) { }

	public virtual bool get_NoUseDirtyTracker() { }

	public virtual Nullable<Int32> GetLength() { }

	public virtual int Serialize(ref Byte[] bytes, int offset, Nullable<UInt32> value) { }

}
