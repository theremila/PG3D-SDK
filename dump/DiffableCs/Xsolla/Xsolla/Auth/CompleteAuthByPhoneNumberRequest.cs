namespace Xsolla.Auth;

internal class CompleteAuthByPhoneNumberRequest
{
	public string phone_number; //Field offset: 0x10
	public string code; //Field offset: 0x18
	public string operation_id; //Field offset: 0x20

	public CompleteAuthByPhoneNumberRequest() { }

}
