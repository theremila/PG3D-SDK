//Type is in global namespace

public class AGSSocialUser : IUserProfile
{
	private AGSPlayer player; //Field offset: 0x10

	public override string id
	{
		 get { } //Length: 27
	}

	public override Texture2D image
	{
		 get { } //Length: 86
	}

	public override bool isFriend
	{
		 get { } //Length: 434
	}

	public override UserState state
	{
		 get { } //Length: 89
	}

	public override string userName
	{
		 get { } //Length: 27
	}

	public AGSSocialUser() { }

	public AGSSocialUser(AGSPlayer player) { }

	public override string get_id() { }

	public override Texture2D get_image() { }

	public override bool get_isFriend() { }

	public override UserState get_state() { }

	public override string get_userName() { }

}
