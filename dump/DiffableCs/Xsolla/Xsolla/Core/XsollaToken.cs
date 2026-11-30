namespace Xsolla.Core;

public static class XsollaToken
{
	private const string SaveKey; //Field offset: 0x0
	[CompilerGenerated]
	private static TokenData <Instance>k__BackingField; //Field offset: 0x0

	public static string AccessToken
	{
		 get { } //Length: 68
	}

	public static bool Exists
	{
		 get { } //Length: 58
	}

	private static TokenData Instance
	{
		[CompilerGenerated]
		private get { } //Length: 54
		[CompilerGenerated]
		private set { } //Length: 81
	}

	public static string RefreshToken
	{
		 get { } //Length: 68
	}

	public static void Create(string accessToken) { }

	public static void Create(string accessToken, string refreshToken) { }

	public static void DeleteSavedInstance() { }

	public static string get_AccessToken() { }

	public static bool get_Exists() { }

	[CompilerGenerated]
	private static TokenData get_Instance() { }

	public static string get_RefreshToken() { }

	private static void SaveInstance() { }

	[CompilerGenerated]
	private static void set_Instance(TokenData value) { }

	public static bool TryLoadInstance() { }

}
