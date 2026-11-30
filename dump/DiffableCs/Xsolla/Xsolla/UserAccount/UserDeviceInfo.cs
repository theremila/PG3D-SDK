namespace Xsolla.UserAccount;

public class UserDeviceInfo
{
	public int id; //Field offset: 0x10
	public string type; //Field offset: 0x18
	public string device; //Field offset: 0x20
	public string last_used_at; //Field offset: 0x28

	public UserDeviceInfo() { }

}
