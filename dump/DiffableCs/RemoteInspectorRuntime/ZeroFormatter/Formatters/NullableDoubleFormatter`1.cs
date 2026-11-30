namespace ZeroFormatter.Formatters;

internal class NullableDoubleFormatter : Formatter<TTypeResolver, Nullable`1<Double>>
{

	public virtual bool NoUseDirtyTracker
	{
		 get { } //Length: 3
	}

	public NullableDoubleFormatter`1() { }

	public virtual Nullable<Double> Deserialize(ref Byte[] bytes, int offset, DirtyTracker tracker, out int byteSize) { }

	public virtual bool get_NoUseDirtyTracker() { }

	public virtual Nullable<Int32> GetLength() { }

	public virtual int Serialize(ref Byte[] bytes, int offset, Nullable<Double> value) { }

}
