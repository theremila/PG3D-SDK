namespace ZeroFormatter.Formatters;

internal class BooleanFormatter : Formatter<TTypeResolver, Boolean>
{

	public virtual bool NoUseDirtyTracker
	{
		 get { } //Length: 3
	}

	public BooleanFormatter`1() { }

	public virtual bool Deserialize(ref Byte[] bytes, int offset, DirtyTracker tracker, out int byteSize) { }

	public virtual bool get_NoUseDirtyTracker() { }

	public virtual Nullable<Int32> GetLength() { }

	public virtual int Serialize(ref Byte[] bytes, int offset, bool value) { }

}
