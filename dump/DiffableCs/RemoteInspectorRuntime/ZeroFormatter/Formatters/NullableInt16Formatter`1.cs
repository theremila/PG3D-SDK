namespace ZeroFormatter.Formatters;

internal class NullableInt16Formatter : Formatter<TTypeResolver, Nullable`1<Int16>>
{

	public virtual bool NoUseDirtyTracker
	{
		 get { } //Length: 3
	}

	public NullableInt16Formatter`1() { }

	public virtual Nullable<Int16> Deserialize(ref Byte[] bytes, int offset, DirtyTracker tracker, out int byteSize) { }

	public virtual bool get_NoUseDirtyTracker() { }

	public virtual Nullable<Int32> GetLength() { }

	public virtual int Serialize(ref Byte[] bytes, int offset, Nullable<Int16> value) { }

}
