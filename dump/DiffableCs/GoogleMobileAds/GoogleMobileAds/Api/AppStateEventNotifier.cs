namespace GoogleMobileAds.Api;

public class AppStateEventNotifier
{
	private static IAppStateEventClient client; //Field offset: 0x0

	[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType::SubsystemRegistration (4))]
	private static void ResetStaticState() { }

}
