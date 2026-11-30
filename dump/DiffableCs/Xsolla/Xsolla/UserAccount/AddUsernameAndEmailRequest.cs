namespace Xsolla.UserAccount;

internal class AddUsernameAndEmailRequest
{
	public string username; //Field offset: 0x10
	public string password; //Field offset: 0x18
	public string email; //Field offset: 0x20
	public Nullable<Int32> promo_email_agreement; //Field offset: 0x28

	public AddUsernameAndEmailRequest(string username, string password, string email, Nullable<Int32> promo_email_agreement) { }

}
