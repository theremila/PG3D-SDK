namespace ZeroFormatter.DynamicObjectSegments.UsingTheirs.RemoteInspector;

public class RemoteArrayFieldObjectSegment : RemoteArrayField, IZeroFormatterSegment
{
	private static readonly Int32[] __elementSizes; //Field offset: 0x0
	private readonly ArraySegment<Byte> __originalBytes; //Field offset: 0x0
	private readonly DirtyTracker __tracker; //Field offset: 0x0
	private readonly int __binaryLastIndex; //Field offset: 0x0
	private readonly Byte[] __extraFixedBytes; //Field offset: 0x0
	private CacheSegment<TTypeResolver, String> _name; //Field offset: 0x0
	private CacheSegment<TTypeResolver, String> _elementType; //Field offset: 0x0
	private CacheSegment<TTypeResolver, List`1<String>> _value; //Field offset: 0x0

	public virtual string elementType
	{
		 get { } //Length: 24
		 set { } //Length: 24
	}

	public virtual bool isPublic
	{
		 get { } //Length: 70
		 set { } //Length: 74
	}

	public virtual string name
	{
		 get { } //Length: 24
		 set { } //Length: 24
	}

	public virtual List<String> value
	{
		 get { } //Length: 27
		 set { } //Length: 27
	}

	private static RemoteArrayFieldObjectSegment`1() { }

	public RemoteArrayFieldObjectSegment`1(DirtyTracker dirtyTracker, ArraySegment<Byte> originalBytes) { }

	public override bool CanDirectCopy() { }

	public virtual string get_elementType() { }

	public virtual bool get_isPublic() { }

	public virtual string get_name() { }

	public virtual List<String> get_value() { }

	public override ArraySegment<Byte> GetBufferReference() { }

	public override int Serialize(ref Byte[] targetBytes, int offset) { }

	public virtual void set_elementType(string value) { }

	public virtual void set_isPublic(bool value) { }

	public virtual void set_name(string value) { }

	public virtual void set_value(List<String> value) { }

}
