namespace AppsFlyerSDK;

public class AFSDKValidateAndLogResult
{
	[CompilerGenerated]
	private AFSDKValidateAndLogStatus <status>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private Dictionary<String, Object> <result>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private Dictionary<String, Object> <errorData>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private string <error>k__BackingField; //Field offset: 0x28

	public private string error
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private Dictionary<String, Object> errorData
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private Dictionary<String, Object> result
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private AFSDKValidateAndLogStatus status
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		private set { } //Length: 4
	}

	private AFSDKValidateAndLogResult(AFSDKValidateAndLogStatus status, Dictionary<String, Object> result, Dictionary<String, Object> errorData, string error) { }

	[CompilerGenerated]
	public string get_error() { }

	[CompilerGenerated]
	public Dictionary<String, Object> get_errorData() { }

	[CompilerGenerated]
	public Dictionary<String, Object> get_result() { }

	[CompilerGenerated]
	public AFSDKValidateAndLogStatus get_status() { }

	public static AFSDKValidateAndLogResult Init(AFSDKValidateAndLogStatus status, Dictionary<String, Object> result, Dictionary<String, Object> errorData, string error) { }

	[CompilerGenerated]
	private void set_error(string value) { }

	[CompilerGenerated]
	private void set_errorData(Dictionary<String, Object> value) { }

	[CompilerGenerated]
	private void set_result(Dictionary<String, Object> value) { }

	[CompilerGenerated]
	private void set_status(AFSDKValidateAndLogStatus value) { }

}
