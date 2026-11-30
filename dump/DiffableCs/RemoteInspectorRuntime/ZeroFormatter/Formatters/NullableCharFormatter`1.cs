namespace ZeroFormatter.Formatters;

internal class NullableCharFormatter : Formatter<TTypeResolver, Nullable`1<Char>>
{

	public virtual bool NoUseDirtyTracker
	{
		 get { } //Length: 3
	}

	public NullableCharFormatter`1() { }

	public virtual Nullable<Char> Deserialize(ref Byte[] bytes, int offset, DirtyTracker tracker, out int byteSize) { }

	public virtual bool get_NoUseDirtyTracker() { }

	public virtual Nullable<Int32> GetLength() { }

	public virtual int Serialize(ref Byte[] bytes, int offset, Nullable<Char> value) { }

}
