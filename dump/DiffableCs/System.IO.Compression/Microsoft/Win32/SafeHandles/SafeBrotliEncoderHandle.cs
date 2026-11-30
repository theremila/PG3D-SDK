namespace Microsoft.Win32.SafeHandles;

internal sealed class SafeBrotliEncoderHandle : SafeHandle
{

	public virtual bool IsInvalid
	{
		 get { } //Length: 9
	}

	public SafeBrotliEncoderHandle() { }

	public virtual bool get_IsInvalid() { }

	protected virtual bool ReleaseHandle() { }

}
