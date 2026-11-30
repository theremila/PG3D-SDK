namespace ZeroFormatter.Formatters;

internal class NullableGuidFormatter : Formatter<TTypeResolver, Nullable`1<Guid>>
{

	public virtual bool NoUseDirtyTracker
	{
		 get { } //Length: 3
	}

	public NullableGuidFormatter`1() { }

	public virtual Nullable<Guid> Deserialize(ref Byte[] bytes, int offset, DirtyTracker tracker, out int byteSize) { }

	public virtual bool get_NoUseDirtyTracker() { }

	public virtual Nullable<Int32> GetLength() { }

	public virtual int Serialize(ref Byte[] bytes, int offset, Nullable<Guid> value) { }

}
