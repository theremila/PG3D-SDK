namespace Xsolla.UserAccount;

public class FoundUser
{
	public string user_id; //Field offset: 0x10
	public string nickname; //Field offset: 0x18
	public bool is_me; //Field offset: 0x20
	public string registered; //Field offset: 0x28
	public string last_login; //Field offset: 0x30
	public string avatar; //Field offset: 0x38
	public string tag; //Field offset: 0x40

	public FoundUser() { }

}
