namespace Xsolla.UserAccount;

[Extension]
internal static class DataClassExtensions
{

	[Extension]
	public static string ToApiParameter(FriendsSearchType provider) { }

	[Extension]
	public static string ToApiParameter(FriendAction provider) { }

	[Extension]
	public static string ToApiParameter(FriendsSearchSort provider) { }

	[Extension]
	public static string ToApiParameter(FriendsSearchOrder provider) { }

}
