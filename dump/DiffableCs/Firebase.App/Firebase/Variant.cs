namespace Firebase;

internal class Variant : IDisposable
{
	private HandleRef swigCPtr; //Field offset: 0x10
	protected bool swigCMemOwn; //Field offset: 0x20

	internal Variant(IntPtr cPtr, bool cMemoryOwn) { }

	public override void Dispose() { }

	public override void Dispose(bool disposing) { }

	public static Variant EmptyMap() { }

	public static Variant EmptyMutableBlob(uint sizeBytes) { }

	public static Variant EmptyVector() { }

	protected virtual void Finalize() { }

	public static Variant FromBlob(Byte[] blob) { }

	public static Variant FromBool(bool value) { }

	public static Variant FromDouble(double value) { }

	public static Variant FromInt64(long value) { }

	public static Variant FromObject(object o) { }

	public static Variant FromString(string value) { }

	internal static HandleRef getCPtr(Variant obj) { }

	public VariantVariantMap map() { }

	public static Variant Null() { }

	public IntPtr untyped_mutable_blob_data() { }

	public VariantList vector() { }

}
