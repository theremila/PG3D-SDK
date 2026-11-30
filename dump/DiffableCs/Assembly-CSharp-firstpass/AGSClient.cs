//Type is in global namespace

[Obfuscation(Exclude = True)]
public class AGSClient : MonoBehaviour
{
	[CompilerGenerated]
	private static Action ServiceReadyEvent; //Field offset: 0x0
	public const string serviceName; //Field offset: 0x0
	public const AmazonLoggingLevel errorLevel; //Field offset: 0x0
	[CompilerGenerated]
	private static Action<String> ServiceNotReadyEvent; //Field offset: 0x8
	public static bool ReinitializeOnFocus; //Field offset: 0x10
	private static bool IsReady; //Field offset: 0x11
	private static bool supportsAchievements; //Field offset: 0x12
	private static bool supportsLeaderboards; //Field offset: 0x13
	private static bool supportsWhispersync; //Field offset: 0x14
	private static readonly string serviceUnavailableOnPlatform; //Field offset: 0x18

	public static event Action<String> ServiceNotReadyEvent
	{
		[CompilerGenerated]
		 add { } //Length: 261
		[CompilerGenerated]
		 remove { } //Length: 261
	}

	public static event Action ServiceReadyEvent
	{
		[CompilerGenerated]
		 add { } //Length: 238
		[CompilerGenerated]
		 remove { } //Length: 238
	}

	private static AGSClient() { }

	public AGSClient() { }

	[CompilerGenerated]
	public static void add_ServiceNotReadyEvent(Action<String> value) { }

	[CompilerGenerated]
	public static void add_ServiceReadyEvent(Action value) { }

	public static void Init() { }

	public static void Init(bool supportsLeaderboards, bool supportsAchievements, bool supportsWhispersync) { }

	public static bool IsServiceReady() { }

	public static void Log(string message) { }

	public static void LogGameCircleError(string errorMessage) { }

	public static void LogGameCircleWarning(string errorMessage) { }

	public static void release() { }

	[CompilerGenerated]
	public static void remove_ServiceNotReadyEvent(Action<String> value) { }

	[CompilerGenerated]
	public static void remove_ServiceReadyEvent(Action value) { }

	public static void ServiceNotReady(string param) { }

	public static void ServiceReady(string empty) { }

	public static void SetPopUpEnabled(bool enabled) { }

	public static void SetPopUpLocation(GameCirclePopupLocation location) { }

	public static void ShowGameCircleOverlay() { }

	public static void ShowSignInPage() { }

	public static void Shutdown() { }

}
