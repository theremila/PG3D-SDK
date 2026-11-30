namespace ZeroFormatter.Formatters;

internal class NullableUInt16Formatter : Formatter<TTypeResolver, Nullable`1<UInt16>>
{

	public virtual bool NoUseDirtyTracker
	{
		 get { } //Length: 3
	}

	public NullableUInt16Formatter`1() { }

	public virtual Nullable<UInt16> Deserialize(ref Byte[] bytes, int offset, DirtyTracker tracker, out int byteSize) { }

	public virtual bool get_NoUseDirtyTracker() { }

	public virtual Nullable<Int32> GetLength() { }

	public virtual int Serialize(ref Byte[] bytes, int offset, Nullable<UInt16> value) { }

}
