namespace Firebase;

public sealed class FirebaseException : Exception
{
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	private int <ErrorCode>k__BackingField; //Field offset: 0x90

	public private int ErrorCode
	{
		[CompilerGenerated]
		 get { } //Length: 7
		[CompilerGenerated]
		private set { } //Length: 7
	}

	public FirebaseException(int errorCode, string message) { }

	[CompilerGenerated]
	public int get_ErrorCode() { }

	[CompilerGenerated]
	private void set_ErrorCode(int value) { }

}
