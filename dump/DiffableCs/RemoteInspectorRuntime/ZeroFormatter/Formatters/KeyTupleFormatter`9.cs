namespace ZeroFormatter.Formatters;

[Preserve(AllMembers = True)]
internal class KeyTupleFormatter : Formatter<TTypeResolver, KeyTuple`8<T1, T2, T3, T4, T5, T6, T7, TRest>>
{
	private readonly Formatter<TTypeResolver, T1> formatter1; //Field offset: 0x0
	private readonly Formatter<TTypeResolver, T2> formatter2; //Field offset: 0x0
	private readonly Formatter<TTypeResolver, T3> formatter3; //Field offset: 0x0
	private readonly Formatter<TTypeResolver, T4> formatter4; //Field offset: 0x0
	private readonly Formatter<TTypeResolver, T5> formatter5; //Field offset: 0x0
	private readonly Formatter<TTypeResolver, T6> formatter6; //Field offset: 0x0
	private readonly Formatter<TTypeResolver, T7> formatter7; //Field offset: 0x0
	private readonly Formatter<TTypeResolver, TRest> formatter8; //Field offset: 0x0

	public virtual bool NoUseDirtyTracker
	{
		 get { } //Length: 316
	}

	[Preserve]
	public KeyTupleFormatter`9() { }

	public virtual KeyTuple<T1, T2, T3, T4, T5, T6, T7, TRest> Deserialize(ref Byte[] bytes, int offset, DirtyTracker tracker, out int byteSize) { }

	public virtual bool get_NoUseDirtyTracker() { }

	public virtual Nullable<Int32> GetLength() { }

	public virtual int Serialize(ref Byte[] bytes, int offset, KeyTuple<T1, T2, T3, T4, T5, T6, T7, TRest> value) { }

}
