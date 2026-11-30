namespace HuaweiMobileServices.Game;

public interface IJosAppsClient
{

	public ITask<String> AppId
	{
		 get { } //Length: 0
	}

	public ITask<String> get_AppId() { }

	public ITask<Void> Init(AppParams appParams) { }

}
