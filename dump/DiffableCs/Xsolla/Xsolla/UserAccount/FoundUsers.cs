namespace Xsolla.UserAccount;

public class FoundUsers
{
	public List<FoundUser> users; //Field offset: 0x10
	public int offset; //Field offset: 0x18
	public int total_count; //Field offset: 0x1C

	public FoundUsers() { }

}
