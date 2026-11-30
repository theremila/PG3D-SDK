namespace Xsolla.UserAccount;

public static class XsollaUserAccount
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass10_0
	{
		public Action<Error> onError; //Field offset: 0x10
		public Byte[] pictureData; //Field offset: 0x18
		public string boundary; //Field offset: 0x20
		public Action<String> onSuccess; //Field offset: 0x28
		public Action <>9__1; //Field offset: 0x30

		public <>c__DisplayClass10_0() { }

		internal void <UploadUserPicture>b__0(Error error) { }

		internal void <UploadUserPicture>b__1() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass11_0
	{
		public Action<Error> onError; //Field offset: 0x10
		public Action onSuccess; //Field offset: 0x18
		public Action <>9__1; //Field offset: 0x20

		public <>c__DisplayClass11_0() { }

		internal void <DeleteUserPicture>b__0(Error error) { }

		internal void <DeleteUserPicture>b__1() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass13_0
	{
		public Action<Error> onError; //Field offset: 0x10
		public Action<UserEmail> onSuccess; //Field offset: 0x18
		public Action <>9__1; //Field offset: 0x20

		public <>c__DisplayClass13_0() { }

		internal void <GetUserEmail>b__0(Error error) { }

		internal void <GetUserEmail>b__1() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass14_0
	{
		public Action<Error> onError; //Field offset: 0x10
		public Action<LinkingCode> onSuccess; //Field offset: 0x18
		public Action <>9__1; //Field offset: 0x20

		public <>c__DisplayClass14_0() { }

		internal void <RequestLinkingCode>b__0(Error error) { }

		internal void <RequestLinkingCode>b__1() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass16_0
	{
		public Action<UserAttributes> onSuccess; //Field offset: 0x10
		public Action<Error> onError; //Field offset: 0x18
		public UserAttributeType attributeType; //Field offset: 0x20
		public List<String> keys; //Field offset: 0x28
		public string userId; //Field offset: 0x30
		public Action <>9__2; //Field offset: 0x38

		public <>c__DisplayClass16_0() { }

		internal void <GetUserAttributes>b__0(List<UserAttribute> response) { }

		internal void <GetUserAttributes>b__1(Error error) { }

		internal void <GetUserAttributes>b__2() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass17_0
	{
		public Action<Error> onError; //Field offset: 0x10
		public List<UserAttribute> attributes; //Field offset: 0x18
		public Action onSuccess; //Field offset: 0x20
		public Action <>9__1; //Field offset: 0x28

		public <>c__DisplayClass17_0() { }

		internal void <UpdateUserAttributes>b__0(Error error) { }

		internal void <UpdateUserAttributes>b__1() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass18_0
	{
		public Action<Error> onError; //Field offset: 0x10
		public List<String> removingKeys; //Field offset: 0x18
		public Action onSuccess; //Field offset: 0x20
		public Action <>9__1; //Field offset: 0x28

		public <>c__DisplayClass18_0() { }

		internal void <RemoveUserAttributes>b__0(Error error) { }

		internal void <RemoveUserAttributes>b__1() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass19_0
	{
		public Action<Error> onError; //Field offset: 0x10
		public string username; //Field offset: 0x18
		public string password; //Field offset: 0x20
		public string email; //Field offset: 0x28
		public Action<AddUsernameAndEmailResult> onSuccess; //Field offset: 0x30
		public string redirectUri; //Field offset: 0x38
		public Nullable<Int32> promoEmailAgreement; //Field offset: 0x40
		public Action <>9__1; //Field offset: 0x48

		public <>c__DisplayClass19_0() { }

		internal void <AddUsernameEmailAuthToAccount>b__0(Error error) { }

		internal void <AddUsernameEmailAuthToAccount>b__1() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass20_0
	{
		public Action<UserDevicesInfo> onSuccess; //Field offset: 0x10
		public Action<Error> onError; //Field offset: 0x18
		public Action <>9__2; //Field offset: 0x20

		public <>c__DisplayClass20_0() { }

		internal void <GetUserDevices>b__0(List<UserDeviceInfo> response) { }

		internal void <GetUserDevices>b__1(Error error) { }

		internal void <GetUserDevices>b__2() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass21_0
	{
		public Action<Error> onError; //Field offset: 0x10
		public DeviceType deviceType; //Field offset: 0x18
		public string device; //Field offset: 0x20
		public string deviceId; //Field offset: 0x28
		public Action onSuccess; //Field offset: 0x30
		public Action <>9__1; //Field offset: 0x38

		public <>c__DisplayClass21_0() { }

		internal void <LinkDeviceToAccount>b__0(Error error) { }

		internal void <LinkDeviceToAccount>b__1() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass22_0
	{
		public Action<Error> onError; //Field offset: 0x10
		public int deviceId; //Field offset: 0x18
		public Action onSuccess; //Field offset: 0x20
		public Action <>9__1; //Field offset: 0x28

		public <>c__DisplayClass22_0() { }

		internal void <UnlinkDeviceFromAccount>b__0(Error error) { }

		internal void <UnlinkDeviceFromAccount>b__1() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass23_0
	{
		public Action<Error> onError; //Field offset: 0x10
		public Action<UserSocialFriends> onSuccess; //Field offset: 0x18
		public SocialProvider platform; //Field offset: 0x20
		public int offset; //Field offset: 0x24
		public int limit; //Field offset: 0x28
		public bool withXlUid; //Field offset: 0x2C
		public Action <>9__1; //Field offset: 0x30

		public <>c__DisplayClass23_0() { }

		internal void <GetUserSocialFriends>b__0(Error error) { }

		internal void <GetUserSocialFriends>b__1() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass24_0
	{
		public Action<Error> onError; //Field offset: 0x10
		public Action onSuccess; //Field offset: 0x18
		public SocialProvider platform; //Field offset: 0x20
		public Action <>9__1; //Field offset: 0x28

		public <>c__DisplayClass24_0() { }

		internal void <UpdateUserSocialFriends>b__0(Error error) { }

		internal void <UpdateUserSocialFriends>b__1() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass25_0
	{
		public Action<Error> onError; //Field offset: 0x10
		public FriendsSearchType type; //Field offset: 0x18
		public Action<UserFriends> onSuccess; //Field offset: 0x20
		public FriendsSearchSort sortBy; //Field offset: 0x28
		public FriendsSearchOrder sortOrder; //Field offset: 0x2C
		public int offset; //Field offset: 0x30
		public int limit; //Field offset: 0x34
		public Action <>9__1; //Field offset: 0x38

		public <>c__DisplayClass25_0() { }

		internal void <GetUserFriends>b__0(Error error) { }

		internal void <GetUserFriends>b__1() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass26_0
	{
		public Action<Error> onError; //Field offset: 0x10
		public FriendAction action; //Field offset: 0x18
		public string user; //Field offset: 0x20
		public Action onSuccess; //Field offset: 0x28
		public Action <>9__1; //Field offset: 0x30

		public <>c__DisplayClass26_0() { }

		internal void <UpdateUserFriends>b__0(Error error) { }

		internal void <UpdateUserFriends>b__1() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass27_0
	{
		public Action<Error> onError; //Field offset: 0x10
		public SocialProvider providerName; //Field offset: 0x18
		public Action<LinkSocialProviderLink> onSuccess; //Field offset: 0x20
		public string redirectUri; //Field offset: 0x28
		public Action <>9__1; //Field offset: 0x30

		public <>c__DisplayClass27_0() { }

		internal void <LinkSocialProvider>b__0(Error error) { }

		internal void <LinkSocialProvider>b__1() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass28_0
	{
		public Action<LinkedSocialNetworks> onSuccess; //Field offset: 0x10
		public Action<Error> onError; //Field offset: 0x18
		public Action <>9__2; //Field offset: 0x20

		public <>c__DisplayClass28_0() { }

		internal void <GetLinkedSocialProviders>b__0(List<LinkedSocialNetwork> response) { }

		internal void <GetLinkedSocialProviders>b__1(Error error) { }

		internal void <GetLinkedSocialProviders>b__2() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass4_0
	{
		public Action<Error> onError; //Field offset: 0x10
		public UserInfoUpdate info; //Field offset: 0x18
		public Action<UserInfo> onSuccess; //Field offset: 0x20
		public Action <>9__1; //Field offset: 0x28

		public <>c__DisplayClass4_0() { }

		internal void <UpdateUserInfo>b__0(Error error) { }

		internal void <UpdateUserInfo>b__1() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass5_0
	{
		public Action<Error> onError; //Field offset: 0x10
		public string nickname; //Field offset: 0x18
		public int offset; //Field offset: 0x20
		public int limit; //Field offset: 0x24
		public Action<FoundUsers> onSuccess; //Field offset: 0x28
		public Action <>9__1; //Field offset: 0x30

		public <>c__DisplayClass5_0() { }

		internal void <SearchUsers>b__0(Error error) { }

		internal void <SearchUsers>b__1() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass6_0
	{
		public Action<Error> onError; //Field offset: 0x10
		public string userId; //Field offset: 0x18
		public Action<UserPublicInfo> onSuccess; //Field offset: 0x20
		public Action <>9__1; //Field offset: 0x28

		public <>c__DisplayClass6_0() { }

		internal void <GetPublicInfo>b__0(Error error) { }

		internal void <GetPublicInfo>b__1() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass7_0
	{
		public Action<Error> onError; //Field offset: 0x10
		public Action<UserPhoneNumber> onSuccess; //Field offset: 0x18
		public Action <>9__1; //Field offset: 0x20

		public <>c__DisplayClass7_0() { }

		internal void <GetUserPhoneNumber>b__0(Error error) { }

		internal void <GetUserPhoneNumber>b__1() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass8_0
	{
		public Action<Error> onError; //Field offset: 0x10
		public string phoneNumber; //Field offset: 0x18
		public Action onSuccess; //Field offset: 0x20
		public Action <>9__1; //Field offset: 0x28

		public <>c__DisplayClass8_0() { }

		internal void <UpdateUserPhoneNumber>b__0(Error error) { }

		internal void <UpdateUserPhoneNumber>b__1() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass9_0
	{
		public Action<Error> onError; //Field offset: 0x10
		public string phoneNumber; //Field offset: 0x18
		public Action onSuccess; //Field offset: 0x20
		public Action <>9__1; //Field offset: 0x28

		public <>c__DisplayClass9_0() { }

		internal void <DeleteUserPhoneNumber>b__0(Error error) { }

		internal void <DeleteUserPhoneNumber>b__1() { }

	}


	private static string BaseUrl
	{
		private get { } //Length: 44
	}

	private static string StoreProjectId
	{
		private get { } //Length: 30
	}

	public static void AddUsernameEmailAuthToAccount(string username, string password, string email, Action<AddUsernameAndEmailResult> onSuccess, Action<Error> onError, string redirectUri = null, Nullable<Int32> promoEmailAgreement = null) { }

	public static void CheckUserAge(string dateOfBirth, Action<CheckUserAgeResult> onSuccess, Action<Error> onError) { }

	public static void DeleteUserPhoneNumber(string phoneNumber, Action onSuccess, Action<Error> onError) { }

	public static void DeleteUserPicture(Action onSuccess, Action<Error> onError) { }

	private static string get_BaseUrl() { }

	private static string get_StoreProjectId() { }

	public static void GetLinkedSocialProviders(Action<LinkedSocialNetworks> onSuccess, Action<Error> onError) { }

	public static void GetPublicInfo(string userId, Action<UserPublicInfo> onSuccess, Action<Error> onError) { }

	public static void GetUserAttributes(UserAttributeType attributeType, List<String> keys, string userId, Action<UserAttributes> onSuccess, Action<Error> onError) { }

	public static void GetUserDevices(Action<UserDevicesInfo> onSuccess, Action<Error> onError) { }

	public static void GetUserEmail(Action<UserEmail> onSuccess, Action<Error> onError) { }

	public static void GetUserFriends(FriendsSearchType type, Action<UserFriends> onSuccess, Action<Error> onError, FriendsSearchSort sortBy = 0, FriendsSearchOrder sortOrder = 0, int limit = 20, int offset = 0) { }

	public static void GetUserPhoneNumber(Action<UserPhoneNumber> onSuccess, Action<Error> onError) { }

	public static void GetUserSocialFriends(Action<UserSocialFriends> onSuccess, Action<Error> onError, SocialProvider platform = 0, int offset = 0, int limit = 500, bool withXlUid = false) { }

	public static void LinkConsoleAccount(string userId, string platform, string confirmationCode, Action onSuccess, Action<Error> onError) { }

	public static void LinkDeviceToAccount(DeviceType deviceType, string device, string deviceId, Action onSuccess, Action<Error> onError) { }

	public static void LinkSocialProvider(SocialProvider providerName, Action<LinkSocialProviderLink> onSuccess, Action<Error> onError, string redirectUri = null) { }

	public static void RemoveUserAttributes(List<String> removingKeys, Action onSuccess, Action<Error> onError) { }

	public static void RequestLinkingCode(Action<LinkingCode> onSuccess, Action<Error> onError) { }

	public static void SearchUsers(string nickname, int offset, int limit, Action<FoundUsers> onSuccess, Action<Error> onError) { }

	public static void UnlinkDeviceFromAccount(int deviceId, Action onSuccess, Action<Error> onError) { }

	public static void UpdateUserAttributes(List<UserAttribute> attributes, Action onSuccess, Action<Error> onError) { }

	public static void UpdateUserFriends(FriendAction action, string user, Action onSuccess, Action<Error> onError) { }

	public static void UpdateUserInfo(UserInfoUpdate info, Action<UserInfo> onSuccess, Action<Error> onError) { }

	public static void UpdateUserPhoneNumber(string phoneNumber, Action onSuccess, Action<Error> onError) { }

	public static void UpdateUserSocialFriends(Action onSuccess, Action<Error> onError, SocialProvider platform = 0) { }

	public static void UploadUserPicture(Byte[] pictureData, string boundary, Action<String> onSuccess, Action<Error> onError) { }

}
