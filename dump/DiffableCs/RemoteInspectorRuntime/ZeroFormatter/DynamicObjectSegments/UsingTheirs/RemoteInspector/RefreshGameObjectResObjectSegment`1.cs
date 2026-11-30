namespace ZeroFormatter.DynamicObjectSegments.UsingTheirs.RemoteInspector;

public class RefreshGameObjectResObjectSegment : RefreshGameObjectRes, IZeroFormatterSegment
{
	private static readonly Int32[] __elementSizes; //Field offset: 0x0
	private readonly ArraySegment<Byte> __originalBytes; //Field offset: 0x0
	private readonly DirtyTracker __tracker; //Field offset: 0x0
	private readonly int __binaryLastIndex; //Field offset: 0x0
	private readonly Byte[] __extraFixedBytes; //Field offset: 0x0
	private CacheSegment<TTypeResolver, String> _error; //Field offset: 0x0
	private RemoteGameObject _gameObject; //Field offset: 0x0

	public virtual string error
	{
		 get { } //Length: 24
		 set { } //Length: 24
	}

	public virtual RemoteGameObject gameObject
	{
		 get { } //Length: 5
		 set { } //Length: 75
	}

	private static RefreshGameObjectResObjectSegment`1() { }

	public RefreshGameObjectResObjectSegment`1(DirtyTracker dirtyTracker, ArraySegment<Byte> originalBytes) { }

	public override bool CanDirectCopy() { }

	public virtual string get_error() { }

	public virtual RemoteGameObject get_gameObject() { }

	public override ArraySegment<Byte> GetBufferReference() { }

	public override int Serialize(ref Byte[] targetBytes, int offset) { }

	public virtual void set_error(string value) { }

	public virtual void set_gameObject(RemoteGameObject value) { }

}
