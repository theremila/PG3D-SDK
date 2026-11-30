namespace Xsolla.Auth;

internal class StartAuthByPhoneNumberRequest
{
	public string link_url; //Field offset: 0x10
	public string phone_number; //Field offset: 0x18
	public Nullable<Boolean> send_link; //Field offset: 0x20

	public StartAuthByPhoneNumberRequest() { }

}
