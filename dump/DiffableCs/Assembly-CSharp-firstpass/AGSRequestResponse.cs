//Type is in global namespace

public class AGSRequestResponse
{
	protected const string PLATFORM_NOT_SUPPORTED_ERROR; //Field offset: 0x0
	protected const string JSON_PARSE_ERROR; //Field offset: 0x0
	public string error; //Field offset: 0x10
	public int userData; //Field offset: 0x18

	public AGSRequestResponse() { }

	public bool IsError() { }

}
