namespace Xsolla.UserAccount;

public class UserFriends
{
	public List<UserFriend> relationships; //Field offset: 0x10
	public string next_url; //Field offset: 0x18
	public string next_after; //Field offset: 0x20

	public UserFriends() { }

}
