namespace UnityEngine.Purchasing;

internal class UnityActivity
{
	private static AndroidJavaClass s_UnityPlayerClass; //Field offset: 0x0

	internal static AndroidJavaObject GetCurrentActivity() { }

	private static AndroidJavaClass GetUnityPlayerClass() { }

	[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType::SubsystemRegistration (4))]
	private static void ResetStaticsOnLoad() { }

}
