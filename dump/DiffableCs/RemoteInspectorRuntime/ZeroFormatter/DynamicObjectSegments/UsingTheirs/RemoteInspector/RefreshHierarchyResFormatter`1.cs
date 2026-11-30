namespace ZeroFormatter.DynamicObjectSegments.UsingTheirs.RemoteInspector;

public class RefreshHierarchyResFormatter : Formatter<TTypeResolver, RefreshHierarchyRes>
{

	public RefreshHierarchyResFormatter`1() { }

	public virtual RefreshHierarchyRes Deserialize(ref Byte[] bytes, int offset, DirtyTracker tracker, out int byteSize) { }

	public virtual Nullable<Int32> GetLength() { }

	public virtual int Serialize(ref Byte[] bytes, int offset, RefreshHierarchyRes value) { }

}
