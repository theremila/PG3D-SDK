namespace ZeroFormatter.Formatters;

internal class NullableInt64Formatter : Formatter<TTypeResolver, Nullable`1<Int64>>
{

	public virtual bool NoUseDirtyTracker
	{
		 get { } //Length: 3
	}

	public NullableInt64Formatter`1() { }

	public virtual Nullable<Int64> Deserialize(ref Byte[] bytes, int offset, DirtyTracker tracker, out int byteSize) { }

	public virtual bool get_NoUseDirtyTracker() { }

	public virtual Nullable<Int32> GetLength() { }

	public virtual int Serialize(ref Byte[] bytes, int offset, Nullable<Int64> value) { }

}
