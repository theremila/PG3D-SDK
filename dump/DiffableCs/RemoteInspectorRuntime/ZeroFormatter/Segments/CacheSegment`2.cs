namespace ZeroFormatter.Segments;

internal struct CacheSegment : IZeroFormatterSegment
{
	private readonly DirtyTracker tracker; //Field offset: 0x0
	private SegmentState state; //Field offset: 0x0
	private ArraySegment<Byte> serializedBytes; //Field offset: 0x0
	private T cached; //Field offset: 0x0

	public T Value
	{
		 get { } //Length: 318
		 set { } //Length: 81
	}

	public CacheSegment`2(DirtyTracker tracker, ArraySegment<Byte> originalBytes) { }

	public override bool CanDirectCopy() { }

	public T get_Value() { }

	public override ArraySegment<Byte> GetBufferReference() { }

	public override int Serialize(ref Byte[] targetBytes, int offset) { }

	public void set_Value(T value) { }

}
