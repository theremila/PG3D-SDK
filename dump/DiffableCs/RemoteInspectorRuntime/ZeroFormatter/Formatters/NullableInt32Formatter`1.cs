namespace ZeroFormatter.Formatters;

internal class NullableInt32Formatter : Formatter<TTypeResolver, Nullable`1<Int32>>
{

	public virtual bool NoUseDirtyTracker
	{
		 get { } //Length: 3
	}

	public NullableInt32Formatter`1() { }

	public virtual Nullable<Int32> Deserialize(ref Byte[] bytes, int offset, DirtyTracker tracker, out int byteSize) { }

	public virtual bool get_NoUseDirtyTracker() { }

	public virtual Nullable<Int32> GetLength() { }

	public virtual int Serialize(ref Byte[] bytes, int offset, Nullable<Int32> value) { }

}
