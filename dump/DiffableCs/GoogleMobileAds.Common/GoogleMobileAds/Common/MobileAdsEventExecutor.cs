namespace GoogleMobileAds.Common;

public class MobileAdsEventExecutor : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class <InvokeInUpdate>c__AnonStorey0
	{
		internal UnityEvent eventParam; //Field offset: 0x10

		public <InvokeInUpdate>c__AnonStorey0() { }

		internal void <>m__0() { }

	}

	public static MobileAdsEventExecutor instance; //Field offset: 0x0
	private static List<Action> adEventsQueue; //Field offset: 0x8
	private static bool adEventsQueueEmpty; //Field offset: 0x10
	private static int UnityMainThreadId; //Field offset: 0x14

	private static MobileAdsEventExecutor() { }

	public MobileAdsEventExecutor() { }

	public void Awake() { }

	public static void ExecuteInUpdate(Action action) { }

	public static void Initialize() { }

	public static void InvokeInUpdate(UnityEvent eventParam) { }

	public static bool IsActive() { }

	public static bool IsOnMainThread() { }

	public void OnDisable() { }

	[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType::SubsystemRegistration (4))]
	private static void ResetStaticState() { }

	public void Update() { }

}
