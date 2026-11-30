namespace ZeroFormatter.Formatters;

internal class SingleFormatter : Formatter<TTypeResolver, Single>
{

	public virtual bool NoUseDirtyTracker
	{
		 get { } //Length: 3
	}

	public SingleFormatter`1() { }

	public virtual float Deserialize(ref Byte[] bytes, int offset, DirtyTracker tracker, out int byteSize) { }

	public virtual bool get_NoUseDirtyTracker() { }

	public virtual Nullable<Int32> GetLength() { }

	public virtual int Serialize(ref Byte[] bytes, int offset, float value) { }

}
