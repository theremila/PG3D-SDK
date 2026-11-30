namespace Facebook.Unity.Settings;

public class FacebookSettings : ScriptableObject
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Action<OnChangeCallback> <>9__85_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal void <SettingsChanged>b__85_0(OnChangeCallback callback) { }

	}

	internal enum BuildTarget : int
	{
		StandaloneOSX = 0,
		StandaloneWindows = 1,
		iOS = 2,
		Android = 3,
		StandaloneWindows64 = 4,
		WebGL = 5,
		WSAPlayer = 6,
		StandaloneLinux64 = 7,
		PS4 = 8,
		XboxOne = 9,
		tvOS = 10,
		Switch = 11,
		Stadia = 12,
		CloudRendering = 13,
		PS5 = 14,
		none = 15,
	}

	internal sealed class OnChangeCallback : MulticastDelegate
	{

		public OnChangeCallback(object object, IntPtr method) { }

		public override IAsyncResult BeginInvoke(AsyncCallback callback, object object) { }

		public override void EndInvoke(IAsyncResult result) { }

		public override void Invoke() { }

	}

	internal class UrlSchemes
	{
		[SerializeField]
		private List<String> list; //Field offset: 0x10

		public List<String> Schemes
		{
			 get { } //Length: 5
			 set { } //Length: 13
		}

		public UrlSchemes(List<String> schemes = null) { }

		public List<String> get_Schemes() { }

		public void set_Schemes(List<String> value) { }

	}

	public const string FacebookSettingsAssetName; //Field offset: 0x0
	public const string FacebookSettingsPath; //Field offset: 0x0
	public const string FacebookSettingsAssetExtension; //Field offset: 0x0
	private static List<OnChangeCallback> onChangeCallbacks; //Field offset: 0x0
	private static FacebookSettings instance; //Field offset: 0x8
	[SerializeField]
	private int selectedAppIndex; //Field offset: 0x18
	[SerializeField]
	private List<String> clientTokens; //Field offset: 0x20
	[SerializeField]
	private List<String> appIds; //Field offset: 0x28
	[SerializeField]
	private List<String> appLabels; //Field offset: 0x30
	[SerializeField]
	private bool cookie; //Field offset: 0x38
	[SerializeField]
	private bool logging; //Field offset: 0x39
	[SerializeField]
	private bool status; //Field offset: 0x3A
	[SerializeField]
	private bool xfbml; //Field offset: 0x3B
	[SerializeField]
	private bool frictionlessRequests; //Field offset: 0x3C
	[SerializeField]
	private string androidKeystorePath; //Field offset: 0x40
	[SerializeField]
	private string iosURLSuffix; //Field offset: 0x48
	[SerializeField]
	private List<UrlSchemes> appLinkSchemes; //Field offset: 0x50
	[SerializeField]
	private string uploadAccessToken; //Field offset: 0x58
	[SerializeField]
	private bool autoLogAppEventsEnabled; //Field offset: 0x60
	[SerializeField]
	private bool advertiserIDCollectionEnabled; //Field offset: 0x61
	private BuildTarget editorBuildTargetName; //Field offset: 0x64

	public static bool AdvertiserIDCollectionEnabled
	{
		 get { } //Length: 79
		 set { } //Length: 134
	}

	public static string AndroidKeystorePath
	{
		 get { } //Length: 79
		 set { } //Length: 161
	}

	public static string AppId
	{
		 get { } //Length: 248
	}

	public static List<String> AppIds
	{
		 get { } //Length: 79
		 set { } //Length: 148
	}

	public static List<String> AppLabels
	{
		 get { } //Length: 79
		 set { } //Length: 148
	}

	public static List<UrlSchemes> AppLinkSchemes
	{
		 get { } //Length: 79
		 set { } //Length: 148
	}

	public static bool AutoLogAppEventsEnabled
	{
		 get { } //Length: 79
		 set { } //Length: 134
	}

	public static string ChannelUrl
	{
		 get { } //Length: 44
	}

	public static string ClientToken
	{
		 get { } //Length: 248
	}

	public static List<String> ClientTokens
	{
		 get { } //Length: 79
		 set { } //Length: 148
	}

	public static bool Cookie
	{
		 get { } //Length: 79
		 set { } //Length: 134
	}

	public static BuildTarget EditorBuildTarget
	{
		 get { } //Length: 78
		 set { } //Length: 83
	}

	public static bool FrictionlessRequests
	{
		 get { } //Length: 79
		 set { } //Length: 134
	}

	public static FacebookSettings Instance
	{
		 get { } //Length: 658
	}

	public static string IosURLSuffix
	{
		 get { } //Length: 79
		 set { } //Length: 161
	}

	public static bool IsValidAppId
	{
		 get { } //Length: 186
	}

	public static bool Logging
	{
		 get { } //Length: 79
		 set { } //Length: 134
	}

	public static FacebookSettings NullableInstance
	{
		 get { } //Length: 404
	}

	public static int SelectedAppIndex
	{
		 get { } //Length: 78
		 set { } //Length: 133
	}

	public static bool Status
	{
		 get { } //Length: 79
		 set { } //Length: 134
	}

	public static string UploadAccessToken
	{
		 get { } //Length: 79
		 set { } //Length: 161
	}

	public static bool Xfbml
	{
		 get { } //Length: 79
		 set { } //Length: 134
	}

	private static FacebookSettings() { }

	public FacebookSettings() { }

	public static bool get_AdvertiserIDCollectionEnabled() { }

	public static string get_AndroidKeystorePath() { }

	public static string get_AppId() { }

	public static List<String> get_AppIds() { }

	public static List<String> get_AppLabels() { }

	public static List<UrlSchemes> get_AppLinkSchemes() { }

	public static bool get_AutoLogAppEventsEnabled() { }

	public static string get_ChannelUrl() { }

	public static string get_ClientToken() { }

	public static List<String> get_ClientTokens() { }

	public static bool get_Cookie() { }

	public static BuildTarget get_EditorBuildTarget() { }

	public static bool get_FrictionlessRequests() { }

	public static FacebookSettings get_Instance() { }

	public static string get_IosURLSuffix() { }

	public static bool get_IsValidAppId() { }

	public static bool get_Logging() { }

	public static FacebookSettings get_NullableInstance() { }

	public static int get_SelectedAppIndex() { }

	public static bool get_Status() { }

	public static string get_UploadAccessToken() { }

	public static bool get_Xfbml() { }

	public static void RegisterChangeEventCallback(OnChangeCallback callback) { }

	public static void set_AdvertiserIDCollectionEnabled(bool value) { }

	public static void set_AndroidKeystorePath(string value) { }

	public static void set_AppIds(List<String> value) { }

	public static void set_AppLabels(List<String> value) { }

	public static void set_AppLinkSchemes(List<UrlSchemes> value) { }

	public static void set_AutoLogAppEventsEnabled(bool value) { }

	public static void set_ClientTokens(List<String> value) { }

	public static void set_Cookie(bool value) { }

	public static void set_EditorBuildTarget(BuildTarget value) { }

	public static void set_FrictionlessRequests(bool value) { }

	public static void set_IosURLSuffix(string value) { }

	public static void set_Logging(bool value) { }

	public static void set_SelectedAppIndex(int value) { }

	public static void set_Status(bool value) { }

	public static void set_UploadAccessToken(string value) { }

	public static void set_Xfbml(bool value) { }

	private static void SettingsChanged() { }

	public static void UnregisterChangeEventCallback(OnChangeCallback callback) { }

}
