namespace GoogleMobileAds.Common;

public class AppStateEventClient : MonoBehaviour, IAppStateEventClient
{
	private static AppStateEventClient instance; //Field offset: 0x0
	[CompilerGenerated]
	private static Action<AppState> <>f__am$cache0; //Field offset: 0x8
	private Action<AppState> AppStateChanged; //Field offset: 0x20

	public override event Action<AppState> AppStateChanged
	{
		 add { } //Length: 172
		 remove { } //Length: 172
	}

	public static AppStateEventClient Instance
	{
		 get { } //Length: 288
	}

	public AppStateEventClient() { }

	[CompilerGenerated]
	private static void <AppStateChanged>m__0(AppState unnamed_param_0) { }

	public override void add_AppStateChanged(Action<AppState> value) { }

	public static AppStateEventClient get_Instance() { }

	private void OnApplicationPause(bool isPaused) { }

	public override void remove_AppStateChanged(Action<AppState> value) { }

}
