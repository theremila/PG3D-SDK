namespace ZeroFormatter.DynamicObjectSegments.UsingTheirs.RemoteInspector;

public class RemoteComponentObjectSegment : RemoteComponent, IZeroFormatterSegment
{
	private static readonly Int32[] __elementSizes; //Field offset: 0x0
	private readonly ArraySegment<Byte> __originalBytes; //Field offset: 0x0
	private readonly DirtyTracker __tracker; //Field offset: 0x0
	private readonly int __binaryLastIndex; //Field offset: 0x0
	private readonly Byte[] __extraFixedBytes; //Field offset: 0x0
	private CacheSegment<TTypeResolver, String> _type; //Field offset: 0x0
	private CacheSegment<TTypeResolver, RemoteField[]> _fields; //Field offset: 0x0
	private CacheSegment<TTypeResolver, RemoteArrayField[]> _arrayFields; //Field offset: 0x0
	private CacheSegment<TTypeResolver, RemoteProperty[]> _properties; //Field offset: 0x0
	private CacheSegment<TTypeResolver, RemoteArrayProperty[]> _arrayProperties; //Field offset: 0x0
	private CacheSegment<TTypeResolver, String> _error; //Field offset: 0x0

	public virtual RemoteArrayField[] arrayFields
	{
		 get { } //Length: 27
		 set { } //Length: 30
	}

	public virtual RemoteArrayProperty[] arrayProperties
	{
		 get { } //Length: 30
		 set { } //Length: 30
	}

	public virtual bool enabled
	{
		 get { } //Length: 70
		 set { } //Length: 74
	}

	public virtual string error
	{
		 get { } //Length: 27
		 set { } //Length: 27
	}

	public virtual RemoteField[] fields
	{
		 get { } //Length: 27
		 set { } //Length: 27
	}

	public virtual bool hasEnabled
	{
		 get { } //Length: 70
		 set { } //Length: 74
	}

	public virtual int instanceId
	{
		 get { } //Length: 70
		 set { } //Length: 74
	}

	public virtual RemoteProperty[] properties
	{
		 get { } //Length: 30
		 set { } //Length: 30
	}

	public virtual string type
	{
		 get { } //Length: 24
		 set { } //Length: 24
	}

	private static RemoteComponentObjectSegment`1() { }

	public RemoteComponentObjectSegment`1(DirtyTracker dirtyTracker, ArraySegment<Byte> originalBytes) { }

	public override bool CanDirectCopy() { }

	public virtual RemoteArrayField[] get_arrayFields() { }

	public virtual RemoteArrayProperty[] get_arrayProperties() { }

	public virtual bool get_enabled() { }

	public virtual string get_error() { }

	public virtual RemoteField[] get_fields() { }

	public virtual bool get_hasEnabled() { }

	public virtual int get_instanceId() { }

	public virtual RemoteProperty[] get_properties() { }

	public virtual string get_type() { }

	public override ArraySegment<Byte> GetBufferReference() { }

	public override int Serialize(ref Byte[] targetBytes, int offset) { }

	public virtual void set_arrayFields(RemoteArrayField[] value) { }

	public virtual void set_arrayProperties(RemoteArrayProperty[] value) { }

	public virtual void set_enabled(bool value) { }

	public virtual void set_error(string value) { }

	public virtual void set_fields(RemoteField[] value) { }

	public virtual void set_hasEnabled(bool value) { }

	public virtual void set_instanceId(int value) { }

	public virtual void set_properties(RemoteProperty[] value) { }

	public virtual void set_type(string value) { }

}
