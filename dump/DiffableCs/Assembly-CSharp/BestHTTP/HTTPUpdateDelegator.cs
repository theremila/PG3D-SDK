namespace BestHTTP;

[ExecuteInEditMode]
public sealed class HTTPUpdateDelegator : MonoBehaviour
{
	[CompilerGenerated]
	private static HTTPUpdateDelegator <Instance>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private static bool <IsCreated>k__BackingField; //Field offset: 0x8
	[CompilerGenerated]
	private static bool <IsThreaded>k__BackingField; //Field offset: 0x9
	[CompilerGenerated]
	private static bool <IsThreadRunning>k__BackingField; //Field offset: 0xA
	[CompilerGenerated]
	private static int <ThreadFrequencyInMS>k__BackingField; //Field offset: 0xC
	public static Func<Boolean> OnBeforeApplicationQuit; //Field offset: 0x10
	public static Action<Boolean> OnApplicationForegroundStateChanged; //Field offset: 0x18
	private static bool IsSetupCalled; //Field offset: 0x20

	public private static HTTPUpdateDelegator Instance
	{
		[CompilerGenerated]
		 get { } //Length: 78
		[CompilerGenerated]
		private set { } //Length: 105
	}

	public private static bool IsCreated
	{
		[CompilerGenerated]
		 get { } //Length: 79
		[CompilerGenerated]
		private set { } //Length: 84
	}

	public static bool IsThreaded
	{
		[CompilerGenerated]
		 get { } //Length: 79
		[CompilerGenerated]
		 set { } //Length: 84
	}

	public private static bool IsThreadRunning
	{
		[CompilerGenerated]
		 get { } //Length: 79
		[CompilerGenerated]
		private set { } //Length: 84
	}

	public static int ThreadFrequencyInMS
	{
		[CompilerGenerated]
		 get { } //Length: 78
		[CompilerGenerated]
		 set { } //Length: 83
	}

	private static HTTPUpdateDelegator() { }

	public HTTPUpdateDelegator() { }

	public static void CheckInstance() { }

	[CompilerGenerated]
	public static HTTPUpdateDelegator get_Instance() { }

	[CompilerGenerated]
	public static bool get_IsCreated() { }

	[CompilerGenerated]
	public static bool get_IsThreaded() { }

	[CompilerGenerated]
	public static bool get_IsThreadRunning() { }

	[CompilerGenerated]
	public static int get_ThreadFrequencyInMS() { }

	private void OnApplicationPause(bool isPaused) { }

	private void OnApplicationQuit() { }

	private void OnDisable() { }

	[CompilerGenerated]
	private static void set_Instance(HTTPUpdateDelegator value) { }

	[CompilerGenerated]
	private static void set_IsCreated(bool value) { }

	[CompilerGenerated]
	public static void set_IsThreaded(bool value) { }

	[CompilerGenerated]
	private static void set_IsThreadRunning(bool value) { }

	[CompilerGenerated]
	public static void set_ThreadFrequencyInMS(int value) { }

	private void Setup() { }

	private void ThreadFunc(object obj) { }

	private void Update() { }

}
