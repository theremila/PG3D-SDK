namespace HuaweiMobileServices.Game;

public interface IGamesClient
{

	public ITask<String> AppId
	{
		 get { } //Length: 0
	}

	public ITask<Boolean> CancelGameService() { }

	public ITask<String> get_AppId() { }

	public ITask<Void> SetPopupsPosition(int paramInt) { }

}
