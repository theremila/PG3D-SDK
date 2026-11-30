namespace Xsolla.Core;

public class XsollaSettings : ScriptableObject
{
	private const string SETTINGS_ASSET_NAME; //Field offset: 0x0
	private const string SETTINGS_ASSET_PATH; //Field offset: 0x0
	private const string SETTINGS_ASSET_EXTENSION; //Field offset: 0x0
	[CompilerGenerated]
	private static bool <PayStationGroupFoldout>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private static bool <RedirectPolicyGroupFoldout>k__BackingField; //Field offset: 0x1
	private static XsollaSettings _instance; //Field offset: 0x8
	[SerializeField]
	private string loginId; //Field offset: 0x18
	[SerializeField]
	private string callbackUrl; //Field offset: 0x20
	[SerializeField]
	private bool invalidateExistingSessions; //Field offset: 0x28
	[SerializeField]
	private int oauthClientId; //Field offset: 0x2C
	[SerializeField]
	private string storeProjectId; //Field offset: 0x30
	[SerializeField]
	private bool isSandbox; //Field offset: 0x38
	[SerializeField]
	private bool inAppBrowserEnabled; //Field offset: 0x39
	[SerializeField]
	private bool packInAppBrowserInBuild; //Field offset: 0x3A
	[SerializeField]
	private RedirectPolicySettings desktopRedirectPolicySettings; //Field offset: 0x40
	[SerializeField]
	private RedirectPolicySettings webglRedirectPolicySettings; //Field offset: 0x48
	[SerializeField]
	private RedirectPolicySettings androidRedirectPolicySettings; //Field offset: 0x50
	[SerializeField]
	private RedirectPolicySettings iosRedirectPolicySettings; //Field offset: 0x58
	[SerializeField]
	private PayStationUISettings desktopPayStationUISettings; //Field offset: 0x60
	[SerializeField]
	private PayStationUISettings webglPayStationUISettings; //Field offset: 0x68
	[SerializeField]
	private PayStationUISettings androidPayStationUISettings; //Field offset: 0x70
	[SerializeField]
	private PayStationUISettings iosPayStationUISettings; //Field offset: 0x78
	[SerializeField]
	private string facebookAppId; //Field offset: 0x80
	[SerializeField]
	private string facebookClientToken; //Field offset: 0x88
	[SerializeField]
	private string googleServerId; //Field offset: 0x90
	[SerializeField]
	private string wechatAppId; //Field offset: 0x98
	[SerializeField]
	private string qqAppId; //Field offset: 0xA0
	[SerializeField]
	private LogLevel logLevel; //Field offset: 0xA8

	public static PayStationUISettings AndroidPayStationUISettings
	{
		 get { } //Length: 30
		 set { } //Length: 47
	}

	public static RedirectPolicySettings AndroidRedirectPolicySettings
	{
		 get { } //Length: 30
		 set { } //Length: 47
	}

	public static string CallbackUrl
	{
		 get { } //Length: 30
		 set { } //Length: 47
	}

	public static PayStationUISettings DesktopPayStationUISettings
	{
		 get { } //Length: 30
		 set { } //Length: 47
	}

	public static RedirectPolicySettings DesktopRedirectPolicySettings
	{
		 get { } //Length: 30
		 set { } //Length: 47
	}

	public static string FacebookAppId
	{
		 get { } //Length: 33
		 set { } //Length: 53
	}

	public static string FacebookClientToken
	{
		 get { } //Length: 33
		 set { } //Length: 53
	}

	public static string GoogleServerId
	{
		 get { } //Length: 33
		 set { } //Length: 53
	}

	public static bool InAppBrowserEnabled
	{
		 get { } //Length: 30
		 set { } //Length: 35
	}

	public static XsollaSettings Instance
	{
		 get { } //Length: 459
	}

	public static bool InvalidateExistingSessions
	{
		 get { } //Length: 30
		 set { } //Length: 35
	}

	public static PayStationUISettings IosPayStationUISettings
	{
		 get { } //Length: 30
		 set { } //Length: 47
	}

	public static RedirectPolicySettings IosRedirectPolicySettings
	{
		 get { } //Length: 30
		 set { } //Length: 47
	}

	public static bool IsSandbox
	{
		 get { } //Length: 30
		 set { } //Length: 35
	}

	public static string LoginId
	{
		 get { } //Length: 30
		 set { } //Length: 47
	}

	public static LogLevel LogLevel
	{
		 get { } //Length: 32
		 set { } //Length: 37
	}

	public static int OAuthClientId
	{
		 get { } //Length: 29
		 set { } //Length: 34
	}

	public static bool PackInAppBrowserInBuild
	{
		 get { } //Length: 30
		 set { } //Length: 35
	}

	public static bool PayStationGroupFoldout
	{
		[CompilerGenerated]
		 get { } //Length: 54
		[CompilerGenerated]
		 set { } //Length: 59
	}

	public static string QqAppId
	{
		 get { } //Length: 33
		 set { } //Length: 53
	}

	public static bool RedirectPolicyGroupFoldout
	{
		[CompilerGenerated]
		 get { } //Length: 55
		[CompilerGenerated]
		 set { } //Length: 60
	}

	public static string StoreProjectId
	{
		 get { } //Length: 30
		 set { } //Length: 47
	}

	public static PayStationUISettings WebglPayStationUISettings
	{
		 get { } //Length: 30
		 set { } //Length: 47
	}

	public static RedirectPolicySettings WebglRedirectPolicySettings
	{
		 get { } //Length: 30
		 set { } //Length: 47
	}

	public static string WeChatAppId
	{
		 get { } //Length: 33
		 set { } //Length: 53
	}

	public XsollaSettings() { }

	private static string FindEditor(string path) { }

	public static PayStationUISettings get_AndroidPayStationUISettings() { }

	public static RedirectPolicySettings get_AndroidRedirectPolicySettings() { }

	public static string get_CallbackUrl() { }

	public static PayStationUISettings get_DesktopPayStationUISettings() { }

	public static RedirectPolicySettings get_DesktopRedirectPolicySettings() { }

	public static string get_FacebookAppId() { }

	public static string get_FacebookClientToken() { }

	public static string get_GoogleServerId() { }

	public static bool get_InAppBrowserEnabled() { }

	public static XsollaSettings get_Instance() { }

	public static bool get_InvalidateExistingSessions() { }

	public static PayStationUISettings get_IosPayStationUISettings() { }

	public static RedirectPolicySettings get_IosRedirectPolicySettings() { }

	public static bool get_IsSandbox() { }

	public static string get_LoginId() { }

	public static LogLevel get_LogLevel() { }

	public static int get_OAuthClientId() { }

	public static bool get_PackInAppBrowserInBuild() { }

	[CompilerGenerated]
	public static bool get_PayStationGroupFoldout() { }

	public static string get_QqAppId() { }

	[CompilerGenerated]
	public static bool get_RedirectPolicyGroupFoldout() { }

	public static string get_StoreProjectId() { }

	public static PayStationUISettings get_WebglPayStationUISettings() { }

	public static RedirectPolicySettings get_WebglRedirectPolicySettings() { }

	public static string get_WeChatAppId() { }

	private static void MarkAssetDirty() { }

	private static void SaveAsset(string directory, string name) { }

	public static void set_AndroidPayStationUISettings(PayStationUISettings value) { }

	public static void set_AndroidRedirectPolicySettings(RedirectPolicySettings value) { }

	public static void set_CallbackUrl(string value) { }

	public static void set_DesktopPayStationUISettings(PayStationUISettings value) { }

	public static void set_DesktopRedirectPolicySettings(RedirectPolicySettings value) { }

	public static void set_FacebookAppId(string value) { }

	public static void set_FacebookClientToken(string value) { }

	public static void set_GoogleServerId(string value) { }

	public static void set_InAppBrowserEnabled(bool value) { }

	public static void set_InvalidateExistingSessions(bool value) { }

	public static void set_IosPayStationUISettings(PayStationUISettings value) { }

	public static void set_IosRedirectPolicySettings(RedirectPolicySettings value) { }

	public static void set_IsSandbox(bool value) { }

	public static void set_LoginId(string value) { }

	public static void set_LogLevel(LogLevel value) { }

	public static void set_OAuthClientId(int value) { }

	public static void set_PackInAppBrowserInBuild(bool value) { }

	[CompilerGenerated]
	public static void set_PayStationGroupFoldout(bool value) { }

	public static void set_QqAppId(string value) { }

	[CompilerGenerated]
	public static void set_RedirectPolicyGroupFoldout(bool value) { }

	public static void set_StoreProjectId(string value) { }

	public static void set_WebglPayStationUISettings(PayStationUISettings value) { }

	public static void set_WebglRedirectPolicySettings(RedirectPolicySettings value) { }

	public static void set_WeChatAppId(string value) { }

}
