namespace Xsolla.Auth;

internal class CompleteAuthByEmailRequest
{
	public string email; //Field offset: 0x10
	public string code; //Field offset: 0x18
	public string operation_id; //Field offset: 0x20

	public CompleteAuthByEmailRequest() { }

}
