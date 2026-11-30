namespace Xsolla.UserAccount;

public class UserFriend
{
	public string status_outgoing; //Field offset: 0x10
	public string status_incoming; //Field offset: 0x18
	public UserInfo user; //Field offset: 0x20
	public float updated; //Field offset: 0x28

	public UserFriend() { }

	public bool IsOnline() { }

}
