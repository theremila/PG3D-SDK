namespace Xsolla.Auth;

internal class StartAuthByEmailRequest
{
	public string email; //Field offset: 0x10
	public string link_url; //Field offset: 0x18
	public Nullable<Boolean> send_link; //Field offset: 0x20

	public StartAuthByEmailRequest() { }

}
