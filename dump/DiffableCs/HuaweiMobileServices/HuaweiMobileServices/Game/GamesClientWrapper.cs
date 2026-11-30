namespace HuaweiMobileServices.Game;

internal class GamesClientWrapper : JavaObjectWrapper, IGamesClient
{

	public override ITask<String> AppId
	{
		 get { } //Length: 103
	}

	public GamesClientWrapper(AndroidJavaObject javaObject) { }

	public override ITask<Boolean> CancelGameService() { }

	public override ITask<String> get_AppId() { }

	public override ITask<Void> SetPopupsPosition(int paramInt) { }

}
