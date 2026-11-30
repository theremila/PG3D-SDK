namespace GoogleMobileAds.Api;

public class MobileAds
{
	private static MobileAds instance; //Field offset: 0x0
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	private static bool <RaiseAdEventsOnUnityMainThread>k__BackingField; //Field offset: 0x8

	[Obsolete("Use MobileAdsEventExecutor.ExecuteInUpdate() instead.")]
	public static bool RaiseAdEventsOnUnityMainThread
	{
		[CompilerGenerated]
		 get { } //Length: 55
	}

	[CompilerGenerated]
	public static bool get_RaiseAdEventsOnUnityMainThread() { }

	internal static void RaiseAction(Action action) { }

	[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType::SubsystemRegistration (4))]
	private static void ResetStaticState() { }

}
