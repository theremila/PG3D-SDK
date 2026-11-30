namespace CoreHapticsUnity;

public static class CoreHapticsUnityProxy
{
	private sealed class HapticStoppedDelegate : MulticastDelegate
	{

		public HapticStoppedDelegate(object object, IntPtr method) { }

		public override IAsyncResult BeginInvoke(int reason, AsyncCallback callback, object object) { }

		public override void EndInvoke(IAsyncResult result) { }

		public override void Invoke(int reason) { }

	}

	internal sealed class HapticStoppedReasonDelegate : MulticastDelegate
	{

		public HapticStoppedReasonDelegate(object object, IntPtr method) { }

		public override IAsyncResult BeginInvoke(int stopCode, AsyncCallback callback, object object) { }

		public override void EndInvoke(IAsyncResult result) { }

		public override void Invoke(int stopCode) { }

	}

	public static LogsLevel LogLevel; //Field offset: 0x0
	[CompilerGenerated]
	private static HapticStoppedReasonDelegate OnHapticStopped; //Field offset: 0x8
	[CompilerGenerated]
	private static HapticStoppedReasonDelegate OnPatternStopped; //Field offset: 0x10
	private static readonly bool isSupported; //Field offset: 0x18

	public static event HapticStoppedReasonDelegate OnHapticStopped
	{
		[CompilerGenerated]
		 add { } //Length: 242
		[CompilerGenerated]
		 remove { } //Length: 242
	}

	public static event HapticStoppedReasonDelegate OnPatternStopped
	{
		[CompilerGenerated]
		 add { } //Length: 242
		[CompilerGenerated]
		 remove { } //Length: 242
	}

	public static bool IsSupported
	{
		 get { } //Length: 79
	}

	private static void _coreHapticsRegisterCallback(HapticStoppedDelegate patternFinishedCallback, HapticStoppedDelegate engineStoppedCallback) { }

	private static bool _coreHapticsUnityIsSupport() { }

	private static void _coreHapticsUnityPlayContinuous(float intensity, float sharpness, float durationInSeconds) { }

	private static void _coreHapticsUnityPlayTransient(float intensity, float sharpness) { }

	private static void _coreHapticsUnityplayWIthAHAPFile(string filename) { }

	private static void _coreHapticsUnityplayWithAHAPFileFromURLAsString(string url) { }

	private static void _coreHapticsUnityplayWithDictionaryPattern(string jsonDict) { }

	private static void _coreHapticsUnityStop() { }

	private static void _coreHapticsUnityStopPlayer() { }

	private static void _coreHapticsUnityupdateContinuousHaptics(float intensity, float sharpness) { }

	private static CoreHapticsUnityProxy() { }

	[CompilerGenerated]
	public static void add_OnHapticStopped(HapticStoppedReasonDelegate value) { }

	[CompilerGenerated]
	public static void add_OnPatternStopped(HapticStoppedReasonDelegate value) { }

	public static bool get_IsSupported() { }

	[MonoPInvokeCallback(typeof(HapticStoppedDelegate))]
	private static void HapticStoppedCallback(int code) { }

	[MonoPInvokeCallback(typeof(HapticStoppedDelegate))]
	private static void PatternStoppedCallback(int code) { }

	public static void PlayContinuous() { }

	public static void PlayContinuous(float intensity, float sharpness, float durationInSeconds) { }

	public static void PlayFromFileWithName(string filename) { }

	public static void PlayFromFileWithURL(string url) { }

	public static void PlayPattern(string json) { }

	public static void PlayPattern(HapticsPattern pattern) { }

	public static void PlayTransient(float intensity, float sharpness) { }

	public static void PlayTransient() { }

	[CompilerGenerated]
	public static void remove_OnHapticStopped(HapticStoppedReasonDelegate value) { }

	[CompilerGenerated]
	public static void remove_OnPatternStopped(HapticStoppedReasonDelegate value) { }

	private static float RoundToDigits(float val, int digits) { }

	public static void Stop() { }

	public static void StopPlayer() { }

	public static void UpdateContinuousValues(float intensity, float sharpness) { }

}
