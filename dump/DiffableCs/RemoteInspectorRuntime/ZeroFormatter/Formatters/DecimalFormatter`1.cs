namespace ZeroFormatter.Formatters;

internal class DecimalFormatter : Formatter<TTypeResolver, Decimal>
{

	public virtual bool NoUseDirtyTracker
	{
		 get { } //Length: 3
	}

	public DecimalFormatter`1() { }

	public virtual decimal Deserialize(ref Byte[] bytes, int offset, DirtyTracker tracker, out int byteSize) { }

	public virtual bool get_NoUseDirtyTracker() { }

	public virtual Nullable<Int32> GetLength() { }

	public virtual int Serialize(ref Byte[] bytes, int offset, decimal value) { }

}
