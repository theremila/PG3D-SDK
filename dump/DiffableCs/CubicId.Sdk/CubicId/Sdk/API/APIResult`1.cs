namespace CubicId.Sdk.API;

internal class APIResult
{
	[CompilerGenerated]
	private T <Result>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private string <Error>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private int <StatusCode>k__BackingField; //Field offset: 0x0

	public string Error
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public bool IsSuccess
	{
		 get { } //Length: 11
	}

	public T Result
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public int StatusCode
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public APIResult`1() { }

	[CompilerGenerated]
	public string get_Error() { }

	public bool get_IsSuccess() { }

	[CompilerGenerated]
	public T get_Result() { }

	[CompilerGenerated]
	public int get_StatusCode() { }

	[CompilerGenerated]
	public void set_Error(string value) { }

	[CompilerGenerated]
	public void set_Result(T value) { }

	[CompilerGenerated]
	public void set_StatusCode(int value) { }

}
