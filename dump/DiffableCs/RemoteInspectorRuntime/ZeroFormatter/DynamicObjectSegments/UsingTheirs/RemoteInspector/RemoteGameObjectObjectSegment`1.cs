namespace ZeroFormatter.DynamicObjectSegments.UsingTheirs.RemoteInspector;

public class RemoteGameObjectObjectSegment : RemoteGameObject, IZeroFormatterSegment
{
	private static readonly Int32[] __elementSizes; //Field offset: 0x0
	private readonly ArraySegment<Byte> __originalBytes; //Field offset: 0x0
	private readonly DirtyTracker __tracker; //Field offset: 0x0
	private readonly int __binaryLastIndex; //Field offset: 0x0
	private readonly Byte[] __extraFixedBytes; //Field offset: 0x0
	private CacheSegment<TTypeResolver, String> _name; //Field offset: 0x0
	private CacheSegment<TTypeResolver, RemoteComponent[]> _components; //Field offset: 0x0
	private CacheSegment<TTypeResolver, List`1<RemoteGameObject>> _childGameObjects; //Field offset: 0x0

	public virtual bool active
	{
		 get { } //Length: 70
		 set { } //Length: 74
	}

	public virtual List<RemoteGameObject> childGameObjects
	{
		 get { } //Length: 27
		 set { } //Length: 30
	}

	public virtual RemoteComponent[] components
	{
		 get { } //Length: 27
		 set { } //Length: 27
	}

	public virtual int instanceId
	{
		 get { } //Length: 70
		 set { } //Length: 74
	}

	public virtual string name
	{
		 get { } //Length: 24
		 set { } //Length: 24
	}

	public virtual int parentInstanceId
	{
		 get { } //Length: 70
		 set { } //Length: 74
	}

	public virtual int pendingChildCount
	{
		 get { } //Length: 70
		 set { } //Length: 74
	}

	private static RemoteGameObjectObjectSegment`1() { }

	public RemoteGameObjectObjectSegment`1(DirtyTracker dirtyTracker, ArraySegment<Byte> originalBytes) { }

	public override bool CanDirectCopy() { }

	public virtual bool get_active() { }

	public virtual List<RemoteGameObject> get_childGameObjects() { }

	public virtual RemoteComponent[] get_components() { }

	public virtual int get_instanceId() { }

	public virtual string get_name() { }

	public virtual int get_parentInstanceId() { }

	public virtual int get_pendingChildCount() { }

	public override ArraySegment<Byte> GetBufferReference() { }

	public override int Serialize(ref Byte[] targetBytes, int offset) { }

	public virtual void set_active(bool value) { }

	public virtual void set_childGameObjects(List<RemoteGameObject> value) { }

	public virtual void set_components(RemoteComponent[] value) { }

	public virtual void set_instanceId(int value) { }

	public virtual void set_name(string value) { }

	public virtual void set_parentInstanceId(int value) { }

	public virtual void set_pendingChildCount(int value) { }

}
