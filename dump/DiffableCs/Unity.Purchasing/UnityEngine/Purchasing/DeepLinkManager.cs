namespace UnityEngine.Purchasing;

public static class DeepLinkManager
{
	[Nullable(2)]
	private static DeepLinkService s_Instance; //Field offset: 0x0

	[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType::AfterAssembliesLoaded (2))]
	private static void Bootstrap() { }

	[NullableContext(1)]
	public static IDeepLinkService GetDeepLinkService() { }

	[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType::SubsystemRegistration (4))]
	private static void ResetStaticsOnLoad() { }

}
