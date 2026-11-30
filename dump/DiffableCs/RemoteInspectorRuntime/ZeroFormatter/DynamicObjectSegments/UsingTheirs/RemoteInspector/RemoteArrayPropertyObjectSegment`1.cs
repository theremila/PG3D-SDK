namespace ZeroFormatter.DynamicObjectSegments.UsingTheirs.RemoteInspector;

public class RemoteArrayPropertyObjectSegment : RemoteArrayProperty, IZeroFormatterSegment
{
	private static readonly Int32[] __elementSizes; //Field offset: 0x0
	private readonly ArraySegment<Byte> __originalBytes; //Field offset: 0x0
	private readonly DirtyTracker __tracker; //Field offset: 0x0
	private readonly int __binaryLastIndex; //Field offset: 0x0
	private readonly Byte[] __extraFixedBytes; //Field offset: 0x0
	private CacheSegment<TTypeResolver, String> _name; //Field offset: 0x0
	private CacheSegment<TTypeResolver, String> _elementType; //Field offset: 0x0
	private CacheSegment<TTypeResolver, List`1<String>> _value; //Field offset: 0x0
	private CacheSegment<TTypeResolver, String> _exception; //Field offset: 0x0

	public virtual bool canRead
	{
		 get { } //Length: 70
		 set { } //Length: 74
	}

	public virtual bool canWrite
	{
		 get { } //Length: 70
		 set { } //Length: 74
	}

	public virtual string elementType
	{
		 get { } //Length: 27
		 set { } //Length: 27
	}

	public virtual string exception
	{
		 get { } //Length: 27
		 set { } //Length: 27
	}

	public virtual bool isPublicRead
	{
		 get { } //Length: 70
		 set { } //Length: 74
	}

	public virtual bool isPublicWrite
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

	private static RemoteArrayPropertyObjectSegment`1() { }

	public RemoteArrayPropertyObjectSegment`1(DirtyTracker dirtyTracker, ArraySegment<Byte> originalBytes) { }

	public override bool CanDirectCopy() { }

	public virtual bool get_canRead() { }

	public virtual bool get_canWrite() { }

	public virtual string get_elementType() { }

	public virtual string get_exception() { }

	public virtual bool get_isPublicRead() { }

	public virtual bool get_isPublicWrite() { }

	public virtual string get_name() { }

	public virtual List<String> get_value() { }

	public override ArraySegment<Byte> GetBufferReference() { }

	public override int Serialize(ref Byte[] targetBytes, int offset) { }

	public virtual void set_canRead(bool value) { }

	public virtual void set_canWrite(bool value) { }

	public virtual void set_elementType(string value) { }

	public virtual void set_exception(string value) { }

	public virtual void set_isPublicRead(bool value) { }

	public virtual void set_isPublicWrite(bool value) { }

	public virtual void set_name(string value) { }

	public virtual void set_value(List<String> value) { }

}
