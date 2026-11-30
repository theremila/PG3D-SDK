namespace ZeroFormatter.Formatters;

[Preserve(AllMembers = True)]
internal class NullableKeyTupleFormatter : Formatter<TTypeResolver, Nullable`1<KeyTuple`4<T1, T2, T3, T4>>>
{
	private readonly Formatter<TTypeResolver, T1> formatter1; //Field offset: 0x0
	private readonly Formatter<TTypeResolver, T2> formatter2; //Field offset: 0x0
	private readonly Formatter<TTypeResolver, T3> formatter3; //Field offset: 0x0
	private readonly Formatter<TTypeResolver, T4> formatter4; //Field offset: 0x0

	public virtual bool NoUseDirtyTracker
	{
		 get { } //Length: 156
	}

	[Preserve]
	public NullableKeyTupleFormatter`5() { }

	public virtual Nullable<KeyTuple`4<T1, T2, T3, T4>> Deserialize(ref Byte[] bytes, int offset, DirtyTracker tracker, out int byteSize) { }

	public virtual bool get_NoUseDirtyTracker() { }

	public virtual Nullable<Int32> GetLength() { }

	public virtual int Serialize(ref Byte[] bytes, int offset, Nullable<KeyTuple`4<T1, T2, T3, T4>> value) { }

}
