namespace ZeroFormatter.Segments;

[DefaultMember("Item")]
internal class VariableListSegment : ListSegment<TTypeResolver, T>, IZeroFormatterSegment
{

	public virtual T Item
	{
		 get { } //Length: 422
		 set { } //Length: 226
	}

	private VariableListSegment`2(DirtyTracker tracker, ArraySegment<Byte> originalBytes, int length) { }

	public override bool CanDirectCopy() { }

	internal static VariableListSegment<TTypeResolver, T> Create(DirtyTracker tracker, Byte[] bytes, int offset, out int byteSize) { }

	public virtual T get_Item(int index) { }

	public override ArraySegment<Byte> GetBufferReference() { }

	protected virtual int GetOffset(int index) { }

	public override int Serialize(ref Byte[] bytes, int offset) { }

	public virtual void set_Item(int index, T value) { }

}
