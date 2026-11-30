namespace ZeroFormatter.DynamicObjectSegments.UsingTheirs.RemoteInspector;

public class BaseResponseFormatter : Formatter<TTypeResolver, BaseResponse>
{

	public BaseResponseFormatter`1() { }

	public virtual BaseResponse Deserialize(ref Byte[] bytes, int offset, DirtyTracker tracker, out int byteSize) { }

	public virtual Nullable<Int32> GetLength() { }

	public virtual int Serialize(ref Byte[] bytes, int offset, BaseResponse value) { }

}
