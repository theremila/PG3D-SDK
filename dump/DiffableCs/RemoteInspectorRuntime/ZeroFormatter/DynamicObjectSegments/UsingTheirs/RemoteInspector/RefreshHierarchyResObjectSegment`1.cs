namespace ZeroFormatter.DynamicObjectSegments.UsingTheirs.RemoteInspector;

public class RefreshHierarchyResObjectSegment : RefreshHierarchyRes, IZeroFormatterSegment
{
	private static readonly Int32[] __elementSizes; //Field offset: 0x0
	private readonly ArraySegment<Byte> __originalBytes; //Field offset: 0x0
	private readonly DirtyTracker __tracker; //Field offset: 0x0
	private readonly int __binaryLastIndex; //Field offset: 0x0
	private readonly Byte[] __extraFixedBytes; //Field offset: 0x0
	private CacheSegment<TTypeResolver, String> _error; //Field offset: 0x0
	private CacheSegment<TTypeResolver, RemoteScene[]> _scenes; //Field offset: 0x0

	public virtual string error
	{
		 get { } //Length: 24
		 set { } //Length: 24
	}

	public virtual RemoteScene[] scenes
	{
		 get { } //Length: 24
		 set { } //Length: 24
	}

	private static RefreshHierarchyResObjectSegment`1() { }

	public RefreshHierarchyResObjectSegment`1(DirtyTracker dirtyTracker, ArraySegment<Byte> originalBytes) { }

	public override bool CanDirectCopy() { }

	public virtual string get_error() { }

	public virtual RemoteScene[] get_scenes() { }

	public override ArraySegment<Byte> GetBufferReference() { }

	public override int Serialize(ref Byte[] targetBytes, int offset) { }

	public virtual void set_error(string value) { }

	public virtual void set_scenes(RemoteScene[] value) { }

}
