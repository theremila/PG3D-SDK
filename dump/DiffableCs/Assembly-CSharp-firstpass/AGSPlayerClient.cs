//Type is in global namespace

[Obfuscation(Exclude = True)]
public class AGSPlayerClient : MonoBehaviour
{
	[CompilerGenerated]
	private static Action<AGSRequestPlayerResponse> RequestLocalPlayerCompleted; //Field offset: 0x0
	[CompilerGenerated]
	private static Action<AGSRequestFriendIdsResponse> RequestFriendIdsCompleted; //Field offset: 0x8
	[CompilerGenerated]
	private static Action<AGSRequestBatchFriendsResponse> RequestBatchFriendsCompleted; //Field offset: 0x10
	[CompilerGenerated]
	private static Action<Boolean> OnSignedInStateChangedEvent; //Field offset: 0x18
	[CompilerGenerated]
	private static Action<AGSPlayer> PlayerReceivedEvent; //Field offset: 0x20
	[CompilerGenerated]
	private static Action<String> PlayerFailedEvent; //Field offset: 0x28

	public static event Action<Boolean> OnSignedInStateChangedEvent
	{
		[CompilerGenerated]
		 add { } //Length: 261
		[CompilerGenerated]
		 remove { } //Length: 261
	}

	[Obsolete("PlayerFailedEvent is deprecated. Use RequestLocalPlayerCompleted instead.")]
	public static event Action<String> PlayerFailedEvent
	{
		[CompilerGenerated]
		 add { } //Length: 261
		[CompilerGenerated]
		 remove { } //Length: 261
	}

	[Obsolete("PlayerReceivedEvent is deprecated. Use RequestLocalPlayerCompleted instead.")]
	public static event Action<AGSPlayer> PlayerReceivedEvent
	{
		[CompilerGenerated]
		 add { } //Length: 261
		[CompilerGenerated]
		 remove { } //Length: 261
	}

	public static event Action<AGSRequestBatchFriendsResponse> RequestBatchFriendsCompleted
	{
		[CompilerGenerated]
		 add { } //Length: 261
		[CompilerGenerated]
		 remove { } //Length: 261
	}

	public static event Action<AGSRequestFriendIdsResponse> RequestFriendIdsCompleted
	{
		[CompilerGenerated]
		 add { } //Length: 261
		[CompilerGenerated]
		 remove { } //Length: 261
	}

	public static event Action<AGSRequestPlayerResponse> RequestLocalPlayerCompleted
	{
		[CompilerGenerated]
		 add { } //Length: 257
		[CompilerGenerated]
		 remove { } //Length: 257
	}

	private static AGSPlayerClient() { }

	public AGSPlayerClient() { }

	[CompilerGenerated]
	public static void add_OnSignedInStateChangedEvent(Action<Boolean> value) { }

	[CompilerGenerated]
	public static void add_PlayerFailedEvent(Action<String> value) { }

	[CompilerGenerated]
	public static void add_PlayerReceivedEvent(Action<AGSPlayer> value) { }

	[CompilerGenerated]
	public static void add_RequestBatchFriendsCompleted(Action<AGSRequestBatchFriendsResponse> value) { }

	[CompilerGenerated]
	public static void add_RequestFriendIdsCompleted(Action<AGSRequestFriendIdsResponse> value) { }

	[CompilerGenerated]
	public static void add_RequestLocalPlayerCompleted(Action<AGSRequestPlayerResponse> value) { }

	public static void BatchFriendsRequestComplete(string json) { }

	public static bool IsSignedIn() { }

	public static void LocalPlayerFriendsComplete(string json) { }

	public static void OnSignedInStateChanged(bool isSignedIn) { }

	public static void PlayerFailed(string json) { }

	public static void PlayerReceived(string json) { }

	[CompilerGenerated]
	public static void remove_OnSignedInStateChangedEvent(Action<Boolean> value) { }

	[CompilerGenerated]
	public static void remove_PlayerFailedEvent(Action<String> value) { }

	[CompilerGenerated]
	public static void remove_PlayerReceivedEvent(Action<AGSPlayer> value) { }

	[CompilerGenerated]
	public static void remove_RequestBatchFriendsCompleted(Action<AGSRequestBatchFriendsResponse> value) { }

	[CompilerGenerated]
	public static void remove_RequestFriendIdsCompleted(Action<AGSRequestFriendIdsResponse> value) { }

	[CompilerGenerated]
	public static void remove_RequestLocalPlayerCompleted(Action<AGSRequestPlayerResponse> value) { }

	public static void RequestBatchFriends(List<String> friendIds, int userData = 0) { }

	public static void RequestFriendIds(int userData = 0) { }

	public static void RequestLocalPlayer(int userData = 0) { }

}
