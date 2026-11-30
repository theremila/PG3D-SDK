namespace HuaweiMobileServices.Utils;

public class HMSDispatcher : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass15_0
	{
		public Action action; //Field offset: 0x10
		public bool hasRun; //Field offset: 0x18

		public <>c__DisplayClass15_0() { }

		internal void <Invoke>b__0() { }

	}

	private static HMSDispatcher _instance; //Field offset: 0x0
	private static bool _instanceExists; //Field offset: 0x8
	private static Thread _mainThread; //Field offset: 0x10
	private static object _lockObject; //Field offset: 0x18
	private static readonly Queue<Action> _actions; //Field offset: 0x20

	public static bool InstanceExists
	{
		 get { } //Length: 79
		 set { } //Length: 84
	}

	public static bool isMainThread
	{
		 get { } //Length: 92
	}

	private static HMSDispatcher() { }

	public HMSDispatcher() { }

	private void Awake() { }

	public static void CreateDispatcher() { }

	public static bool get_InstanceExists() { }

	public static bool get_isMainThread() { }

	public static void Invoke(Action action) { }

	public static void InvokeAsync(Action action) { }

	private void OnDestroy() { }

	public static void set_InstanceExists(bool value) { }

	private void Update() { }

}
