namespace HuaweiMobileServices.Game;

public class PlayerExtraInfo : JavaObjectWrapper
{

	public override bool IsAdult
	{
		 get { } //Length: 103
	}

	public override bool IsRealName
	{
		 get { } //Length: 103
	}

	public override string OpenId
	{
		 get { } //Length: 87
	}

	public override int PlayerDuration
	{
		 get { } //Length: 103
	}

	public override string PlayerId
	{
		 get { } //Length: 87
	}

	public PlayerExtraInfo(AndroidJavaObject javaObject) { }

	public PlayerExtraInfo(string json) { }

	public override bool get_IsAdult() { }

	public override bool get_IsRealName() { }

	public override string get_OpenId() { }

	public override int get_PlayerDuration() { }

	public override string get_PlayerId() { }

}
