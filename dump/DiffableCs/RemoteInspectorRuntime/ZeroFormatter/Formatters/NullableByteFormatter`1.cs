namespace ZeroFormatter.Formatters;

internal class NullableByteFormatter : Formatter<TTypeResolver, Nullable`1<Byte>>
{

	public virtual bool NoUseDirtyTracker
	{
		 get { } //Length: 3
	}

	public NullableByteFormatter`1() { }

	public virtual Nullable<Byte> Deserialize(ref Byte[] bytes, int offset, DirtyTracker tracker, out int byteSize) { }

	public virtual bool get_NoUseDirtyTracker() { }

	public virtual Nullable<Int32> GetLength() { }

	public virtual int Serialize(ref Byte[] bytes, int offset, Nullable<Byte> value) { }

}
