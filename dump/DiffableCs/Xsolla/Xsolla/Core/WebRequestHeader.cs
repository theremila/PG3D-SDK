namespace Xsolla.Core;

public class WebRequestHeader
{
	[CompilerGenerated]
	private string <Name>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private string <Value>k__BackingField; //Field offset: 0x18

	public string Name
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public string Value
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public WebRequestHeader() { }

	public WebRequestHeader(string name, string value) { }

	public static WebRequestHeader AuthHeader() { }

	public static WebRequestHeader AuthHeader(string token) { }

	public static WebRequestHeader FormDataContentTypeHeader(string boundary) { }

	[CompilerGenerated]
	public string get_Name() { }

	[CompilerGenerated]
	public string get_Value() { }

	public static WebRequestHeader JsonContentTypeHeader() { }

	[CompilerGenerated]
	public void set_Name(string value) { }

	[CompilerGenerated]
	public void set_Value(string value) { }

}
