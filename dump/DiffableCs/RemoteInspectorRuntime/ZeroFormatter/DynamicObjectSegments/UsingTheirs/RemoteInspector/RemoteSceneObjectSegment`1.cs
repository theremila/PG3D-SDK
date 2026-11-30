namespace ZeroFormatter.DynamicObjectSegments.UsingTheirs.RemoteInspector;

public class RemoteSceneObjectSegment : RemoteScene, IZeroFormatterSegment
{
	private static readonly Int32[] __elementSizes; //Field offset: 0x0
	private readonly ArraySegment<Byte> __originalBytes; //Field offset: 0x0
	private readonly DirtyTracker __tracker; //Field offset: 0x0
	private readonly int __binaryLastIndex; //Field offset: 0x0
	private readonly Byte[] __extraFixedBytes; //Field offset: 0x0
	private CacheSegment<TTypeResolver, String> _path; //Field offset: 0x0
	private CacheSegment<TTypeResolver, RemoteGameObject[]> _rootGameObjects; //Field offset: 0x0

	public virtual bool isActive
	{
		 get { } //Length: 70
		 set { } //Length: 74
	}

	public virtual string path
	{
		 get { } //Length: 24
		 set { } //Length: 24
	}

	public virtual RemoteGameObject[] rootGameObjects
	{
		 get { } //Length: 24
		 set { } //Length: 24
	}

	private static RemoteSceneObjectSegment`1() { }

	public RemoteSceneObjectSegment`1(DirtyTracker dirtyTracker, ArraySegment<Byte> originalBytes) { }

	public override bool CanDirectCopy() { }

	public virtual bool get_isActive() { }

	public virtual string get_path() { }

	public virtual RemoteGameObject[] get_rootGameObjects() { }

	public override ArraySegment<Byte> GetBufferReference() { }

	public override int Serialize(ref Byte[] targetBytes, int offset) { }

	public virtual void set_isActive(bool value) { }

	public virtual void set_path(string value) { }

	public virtual void set_rootGameObjects(RemoteGameObject[] value) { }

}
