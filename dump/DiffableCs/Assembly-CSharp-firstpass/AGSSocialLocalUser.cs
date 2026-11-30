//Type is in global namespace

public class AGSSocialLocalUser : AGSSocialUser, ILocalUser, IUserProfile
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass10_0
	{
		public Action<Boolean, String> callback; //Field offset: 0x10

		public <>c__DisplayClass10_0() { }

		internal void <Authenticate>b__0(bool success) { }

	}

	public static AGSPlayer player; //Field offset: 0x0
	public static List<AGSSocialUser> friendList; //Field offset: 0x8

	public override bool authenticated
	{
		 get { } //Length: 60
	}

	public override IUserProfile[] friends
	{
		 get { } //Length: 112
	}

	public virtual string id
	{
		 get { } //Length: 92
	}

	public override bool underage
	{
		 get { } //Length: 86
	}

	private static AGSSocialLocalUser() { }

	public AGSSocialLocalUser() { }

	public override void Authenticate(Action<Boolean> callback) { }

	public override void Authenticate(Action<Boolean, String> callback) { }

	public override bool get_authenticated() { }

	public override IUserProfile[] get_friends() { }

	public virtual string get_id() { }

	public override bool get_underage() { }

	public override void LoadFriends(Action<Boolean> callback) { }

}
