namespace ZeroFormatter.Formatters;

[Preserve(AllMembers = True)]
internal class KeyTupleFormatter : Formatter<TTypeResolver, KeyTuple`2<T1, T2>>
{
	private readonly Formatter<TTypeResolver, T1> formatter1; //Field offset: 0x0
	private readonly Formatter<TTypeResolver, T2> formatter2; //Field offset: 0x0

	public virtual bool NoUseDirtyTracker
	{
		 get { } //Length: 86
	}

	[Preserve]
	public KeyTupleFormatter`3() { }

	public virtual KeyTuple<T1, T2> Deserialize(ref Byte[] bytes, int offset, DirtyTracker tracker, out int byteSize) { }

	public virtual bool get_NoUseDirtyTracker() { }

	public virtual Nullable<Int32> GetLength() { }

	public virtual int Serialize(ref Byte[] bytes, int offset, KeyTuple<T1, T2> value) { }

}
