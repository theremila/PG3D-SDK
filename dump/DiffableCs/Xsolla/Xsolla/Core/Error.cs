namespace Xsolla.Core;

public class Error
{
	public string statusCode; //Field offset: 0x10
	public string errorCode; //Field offset: 0x18
	public string errorMessage; //Field offset: 0x20
	[CompilerGenerated]
	private ErrorType <ErrorType>k__BackingField; //Field offset: 0x28

	public ErrorType ErrorType
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public static Error UnknownError
	{
		 get { } //Length: 151
	}

	public Error(ErrorType errorType = 1, string statusCode = "", string errorCode = "", string errorMessage = "") { }

	[CompilerGenerated]
	public ErrorType get_ErrorType() { }

	public static Error get_UnknownError() { }

	[CompilerGenerated]
	public void set_ErrorType(ErrorType value) { }

	public virtual string ToString() { }

}
