namespace ZeroFormatter.DynamicObjectSegments.UsingTheirs.RemoteInspector;

public class ChangeGameObjectResObjectSegment : ChangeGameObjectRes, IZeroFormatterSegment
{
	private static readonly Int32[] __elementSizes; //Field offset: 0x0
	private readonly ArraySegment<Byte> __originalBytes; //Field offset: 0x0
	private readonly DirtyTracker __tracker; //Field offset: 0x0
	private readonly int __binaryLastIndex; //Field offset: 0x0
	private readonly Byte[] __extraFixedBytes; //Field offset: 0x0
	private CacheSegment<TTypeResolver, String> _error; //Field offset: 0x0

	public virtual string error
	{
		 get { } //Length: 24
		 set { } //Length: 82
	}

	private static ChangeGameObjectResObjectSegment`1() { }

	public ChangeGameObjectResObjectSegment`1(DirtyTracker dirtyTracker, ArraySegment<Byte> originalBytes) { }

	public override bool CanDirectCopy() { }

	public virtual string get_error() { }

	public override ArraySegment<Byte> GetBufferReference() { }

	public override int Serialize(ref Byte[] targetBytes, int offset) { }

	public virtual void set_error(string value) { }

}
