namespace Xsolla.GameKeys;

public static class XsollaGameKeys
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass9_0
	{
		public Action<Error> onError; //Field offset: 0x10
		public string gameCode; //Field offset: 0x18
		public bool sandbox; //Field offset: 0x20
		public Action onSuccess; //Field offset: 0x28
		public Action <>9__1; //Field offset: 0x30

		public <>c__DisplayClass9_0() { }

		internal void <RedeemGameCode>b__0(Error error) { }

		internal void <RedeemGameCode>b__1() { }

	}


	private static string BaseUrl
	{
		private get { } //Length: 72
	}

	private static string get_BaseUrl() { }

	public static void GetDrmList(Action<DrmItems> onSuccess, Action<Error> onError) { }

	public static void GetGameForCatalog(string itemSku, Action<GameItem> onSuccess, Action<Error> onError, string locale = null, string country = null, string additionalFields = "long_description") { }

	public static void GetGameKeyForCatalog(string itemSku, Action<GameKeyItems> onSuccess, Action<Error> onError, string locale = null, string country = null, string additionalFields = "long_description") { }

	public static void GetGameKeysListBySpecifiedGroup(string groupId, Action<GameKeyItems> onSuccess, Action<Error> onError, int limit = 50, int offset = 0, string locale = null, string country = null, string additionalFields = "long_description") { }

	public static void GetGamesList(Action<GameItems> onSuccess, Action<Error> onError, int limit = 50, int offset = 0, string locale = null, string country = null, string additionalFields = "long_description") { }

	public static void GetGamesListBySpecifiedGroup(string groupId, Action<GameItems> onSuccess, Action<Error> onError, int limit = 50, int offset = 0, string locale = null, string country = null, string additionalFields = "long_description") { }

	public static void GetOwnedGames(bool sandbox, Action<GameOwnership> onSuccess, Action<Error> onError, int limit = 50, int offset = 0, string additionalFields = "long_description") { }

	public static void RedeemGameCode(string gameCode, bool sandbox, Action onSuccess, Action<Error> onError) { }

}
