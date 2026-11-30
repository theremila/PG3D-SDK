namespace Xsolla.UserAccount;

public class UserSocialFriends
{
	public int limit; //Field offset: 0x10
	public int offset; //Field offset: 0x14
	public int total_count; //Field offset: 0x18
	public List<UserSocialFriend> data; //Field offset: 0x20
	public string platform; //Field offset: 0x28
	public bool with_xl_uid; //Field offset: 0x30

	public UserSocialFriends() { }

}
