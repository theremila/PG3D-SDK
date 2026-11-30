namespace HuaweiMobileServices.Utils;

public class HMSException : Exception
{
	private int _errorCode; //Field offset: 0x90
	private string _causeMessage; //Field offset: 0x98
	private string _exceptionMessage; //Field offset: 0xA0
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	private readonly AndroidJavaObject <JavaException>k__BackingField; //Field offset: 0xA8

	public int ErrorCode
	{
		 get { } //Length: 191
		 set { } //Length: 4
	}

	internal AndroidJavaObject JavaException
	{
		[CompilerGenerated]
		internal get { } //Length: 8
	}

	public private string WrappedCauseMessage
	{
		 get { } //Length: 541
		private set { } //Length: 3
	}

	public private string WrappedExceptionMessage
	{
		 get { } //Length: 392
		private set { } //Length: 3
	}

	public HMSException(string message) { }

	public HMSException(string message, string causeMessage, string exceptionMessage) { }

	internal HMSException(int errorCode) { }

	internal HMSException(AndroidJavaObject javaObject) { }

	public int get_ErrorCode() { }

	[CompilerGenerated]
	internal AndroidJavaObject get_JavaException() { }

	public string get_WrappedCauseMessage() { }

	public string get_WrappedExceptionMessage() { }

	public void set_ErrorCode(int value) { }

	private void set_WrappedCauseMessage(string value) { }

	private void set_WrappedExceptionMessage(string value) { }

	public virtual string ToString() { }

}
