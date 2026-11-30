namespace ZeroFormatter.Formatters;

internal class DoubleArrayFormatter : Formatter<TTypeResolver, Double[]>
{

	public virtual bool NoUseDirtyTracker
	{
		 get { } //Length: 3
	}

	public DoubleArrayFormatter`1() { }

	public virtual Double[] Deserialize(ref Byte[] bytes, int offset, DirtyTracker tracker, out int byteSize) { }

	public virtual bool get_NoUseDirtyTracker() { }

	public virtual Nullable<Int32> GetLength() { }

	public virtual int Serialize(ref Byte[] bytes, int offset, Double[] value) { }

}
