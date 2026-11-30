namespace UnityEngine.Purchasing.Stores;

internal static class AppInstallInfo
{
	[Nullable(1)]
	private static Lazy<Nullable`1<DateTime>> s_LazyTimestamp; //Field offset: 0x0

	private static AppInstallInfo() { }

	private static Nullable<DateTime> FetchInstallTimestamp() { }

	internal static Nullable<DateTime> GetInstallTimestamp() { }

	[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType::SubsystemRegistration (4))]
	private static void ResetStaticsOnLoad() { }

}
