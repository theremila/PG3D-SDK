namespace Facebook.Unity;

internal static class Constants
{
	private static Nullable<FacebookUnityPlatform> currentPlatform; //Field offset: 0x0

	public static FacebookUnityPlatform CurrentPlatform
	{
		 get { } //Length: 280
	}

	public static bool DebugMode
	{
		 get { } //Length: 64
	}

	public static string GraphApiUserAgent
	{
		 get { } //Length: 473
	}

	public static Uri GraphUrl
	{
		 get { } //Length: 744
	}

	public static bool IsEditor
	{
		 get { } //Length: 64
	}

	public static bool IsWeb
	{
		 get { } //Length: 22
	}

	public static string UnitySDKUserAgent
	{
		 get { } //Length: 86
	}

	public static string UnitySDKUserAgentSuffixLegacy
	{
		 get { } //Length: 268
	}

	public static FacebookUnityPlatform get_CurrentPlatform() { }

	public static bool get_DebugMode() { }

	public static string get_GraphApiUserAgent() { }

	public static Uri get_GraphUrl() { }

	public static bool get_IsEditor() { }

	public static bool get_IsWeb() { }

	public static string get_UnitySDKUserAgent() { }

	public static string get_UnitySDKUserAgentSuffixLegacy() { }

	private static FacebookUnityPlatform GetCurrentPlatform() { }

}
