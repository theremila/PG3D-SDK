namespace ZeroFormatter.Formatters;

internal class DoubleFormatter : Formatter<TTypeResolver, Double>
{

	public virtual bool NoUseDirtyTracker
	{
		 get { } //Length: 3
	}

	public DoubleFormatter`1() { }

	public virtual double Deserialize(ref Byte[] bytes, int offset, DirtyTracker tracker, out int byteSize) { }

	public virtual bool get_NoUseDirtyTracker() { }

	public virtual Nullable<Int32> GetLength() { }

	public virtual int Serialize(ref Byte[] bytes, int offset, double value) { }

}
