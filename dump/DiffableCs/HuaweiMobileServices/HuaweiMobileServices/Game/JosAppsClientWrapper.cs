namespace HuaweiMobileServices.Game;

internal class JosAppsClientWrapper : JavaObjectWrapper, IJosAppsClient
{

	public override ITask<String> AppId
	{
		 get { } //Length: 288
	}

	public JosAppsClientWrapper(AndroidJavaObject javaObject) { }

	public override ITask<String> get_AppId() { }

	public override ITask<Void> Init(AppParams appParams) { }

}
