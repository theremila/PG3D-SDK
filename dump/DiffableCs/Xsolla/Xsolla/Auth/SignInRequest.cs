namespace Xsolla.Auth;

internal class SignInRequest
{
	public string username; //Field offset: 0x10
	public string password; //Field offset: 0x18
	public Nullable<Boolean> remember_me; //Field offset: 0x20

	public SignInRequest() { }

}
