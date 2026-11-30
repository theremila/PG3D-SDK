namespace ZeroFormatter.Segments;

[DefaultMember("Item")]
internal class FixedListSegment : ListSegment<TTypeResolver, T>, IZeroFormatterSegment
{
	private readonly int elementSize; //Field offset: 0x0

	public virtual T Item
	{
		 get { } //Length: 343
		 set { } //Length: 379
	}

	private FixedListSegment`2(DirtyTracker tracker, ArraySegment<Byte> originalBytes, int length) { }

	public override bool CanDirectCopy() { }

	internal static FixedListSegment<TTypeResolver, T> Create(DirtyTracker tracker, Byte[] bytes, int offset, out int byteSize) { }

	public virtual T get_Item(int index) { }

	public override ArraySegment<Byte> GetBufferReference() { }

	protected virtual int GetOffset(int index) { }

	public override int Serialize(ref Byte[] bytes, int offset) { }

	public virtual void set_Item(int index, T value) { }

}
