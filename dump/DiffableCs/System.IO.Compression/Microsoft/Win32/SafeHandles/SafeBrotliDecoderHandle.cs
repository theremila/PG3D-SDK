namespace Microsoft.Win32.SafeHandles;

internal sealed class SafeBrotliDecoderHandle : SafeHandle
{

	public virtual bool IsInvalid
	{
		 get { } //Length: 9
	}

	public SafeBrotliDecoderHandle() { }

	public virtual bool get_IsInvalid() { }

	protected virtual bool ReleaseHandle() { }

}
