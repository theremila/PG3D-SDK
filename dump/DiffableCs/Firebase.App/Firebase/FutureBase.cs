namespace Firebase;

internal class FutureBase : IDisposable
{
	private HandleRef swigCPtr; //Field offset: 0x10
	protected bool swigCMemOwn; //Field offset: 0x20

	internal FutureBase(IntPtr cPtr, bool cMemoryOwn) { }

	public override void Dispose() { }

	public override void Dispose(bool disposing) { }

	public int error() { }

	public string error_message() { }

	protected virtual void Finalize() { }

	public FutureStatus status() { }

}
