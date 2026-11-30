namespace Xsolla.UserAccount;

public class LinkedSocialNetwork
{
	public string full_name; //Field offset: 0x10
	public string nickname; //Field offset: 0x18
	public string picture; //Field offset: 0x20
	public string provider; //Field offset: 0x28
	public string social_id; //Field offset: 0x30

	public LinkedSocialNetwork() { }

}
