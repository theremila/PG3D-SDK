namespace ZeroFormatter.Formatters;

internal class NullableBooleanFormatter : Formatter<TTypeResolver, Nullable`1<Boolean>>
{

	public virtual bool NoUseDirtyTracker
	{
		 get { } //Length: 3
	}

	public NullableBooleanFormatter`1() { }

	public virtual Nullable<Boolean> Deserialize(ref Byte[] bytes, int offset, DirtyTracker tracker, out int byteSize) { }

	public virtual bool get_NoUseDirtyTracker() { }

	public virtual Nullable<Int32> GetLength() { }

	public virtual int Serialize(ref Byte[] bytes, int offset, Nullable<Boolean> value) { }

}
