namespace Xsolla.Core;

public class UserInfo
{
	internal class UserBan
	{
		public string date_from; //Field offset: 0x10
		public string date_to; //Field offset: 0x18
		public string reason; //Field offset: 0x20

		public UserBan() { }

	}

	internal class UserGroup
	{
		public int id; //Field offset: 0x10
		public string name; //Field offset: 0x18
		public Nullable<Boolean> is_default; //Field offset: 0x20
		public Nullable<Boolean> is_deletable; //Field offset: 0x22

		public UserGroup() { }

	}

	public string id; //Field offset: 0x10
	public string username; //Field offset: 0x18
	public string nickname; //Field offset: 0x20
	public string name; //Field offset: 0x28
	public string picture; //Field offset: 0x30
	public string birthday; //Field offset: 0x38
	public string first_name; //Field offset: 0x40
	public string last_name; //Field offset: 0x48
	public string gender; //Field offset: 0x50
	public string email; //Field offset: 0x58
	public string phone; //Field offset: 0x60
	public List<UserGroup> groups; //Field offset: 0x68
	public string registered; //Field offset: 0x70
	public string external_id; //Field offset: 0x78
	public string last_login; //Field offset: 0x80
	public UserBan ban; //Field offset: 0x88
	public string country; //Field offset: 0x90
	public string tag; //Field offset: 0x98
	public string connection_information; //Field offset: 0xA0
	public Nullable<Boolean> is_anonymous; //Field offset: 0xA8
	public string phone_auth; //Field offset: 0xB0
	public string presence; //Field offset: 0xB8

	public UserInfo() { }

}
