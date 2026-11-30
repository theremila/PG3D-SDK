//Type is in global namespace

[Obfuscation(Exclude = True)]
public class AGSLeaderboardsClient : MonoBehaviour
{
	[CompilerGenerated]
	private static Action<AGSSubmitScoreResponse> SubmitScoreCompleted; //Field offset: 0x0
	[CompilerGenerated]
	private static Action<AGSRequestLeaderboardsResponse> RequestLeaderboardsCompleted; //Field offset: 0x8
	[CompilerGenerated]
	private static Action<AGSRequestScoreResponse> RequestLocalPlayerScoreCompleted; //Field offset: 0x10
	[CompilerGenerated]
	private static Action<AGSRequestScoreForPlayerResponse> RequestScoreForPlayerCompleted; //Field offset: 0x18
	[CompilerGenerated]
	private static Action<AGSRequestScoresResponse> RequestScoresCompleted; //Field offset: 0x20
	[CompilerGenerated]
	private static Action<AGSRequestPercentilesResponse> RequestPercentileRanksCompleted; //Field offset: 0x28
	[CompilerGenerated]
	private static Action<AGSRequestPercentilesForPlayerResponse> RequestPercentileRanksForPlayerCompleted; //Field offset: 0x30
	[CompilerGenerated]
	private static Action<String, String> SubmitScoreFailedEvent; //Field offset: 0x38
	[CompilerGenerated]
	private static Action<String> SubmitScoreSucceededEvent; //Field offset: 0x40
	[CompilerGenerated]
	private static Action<String> RequestLeaderboardsFailedEvent; //Field offset: 0x48
	[CompilerGenerated]
	private static Action<List`1<AGSLeaderboard>> RequestLeaderboardsSucceededEvent; //Field offset: 0x50
	[CompilerGenerated]
	private static Action<String, String> RequestLocalPlayerScoreFailedEvent; //Field offset: 0x58
	[CompilerGenerated]
	private static Action<String, Int32, Int64> RequestLocalPlayerScoreSucceededEvent; //Field offset: 0x60
	[CompilerGenerated]
	private static Action<String, String> RequestPercentileRanksFailedEvent; //Field offset: 0x68
	[CompilerGenerated]
	private static Action<AGSLeaderboard, List`1<AGSLeaderboardPercentile>, Int32> RequestPercentileRanksSucceededEvent; //Field offset: 0x70

	public static event Action<AGSRequestLeaderboardsResponse> RequestLeaderboardsCompleted
	{
		[CompilerGenerated]
		 add { } //Length: 261
		[CompilerGenerated]
		 remove { } //Length: 261
	}

	[Obsolete("RequestLeaderboardsFailedEvent is deprecated. Use RequestLeaderboardsCompleted instead.")]
	public static event Action<String> RequestLeaderboardsFailedEvent
	{
		[CompilerGenerated]
		 add { } //Length: 261
		[CompilerGenerated]
		 remove { } //Length: 261
	}

	[Obsolete("RequestLeaderboardsSucceededEvent is deprecated. Use RequestLeaderboardsCompleted instead.")]
	public static event Action<List`1<AGSLeaderboard>> RequestLeaderboardsSucceededEvent
	{
		[CompilerGenerated]
		 add { } //Length: 261
		[CompilerGenerated]
		 remove { } //Length: 261
	}

	public static event Action<AGSRequestScoreResponse> RequestLocalPlayerScoreCompleted
	{
		[CompilerGenerated]
		 add { } //Length: 261
		[CompilerGenerated]
		 remove { } //Length: 261
	}

	[Obsolete("RequestLocalPlayerScoreFailedEvent is deprecated. Use RequestLocalPlayerScoreCompleted instead.")]
	public static event Action<String, String> RequestLocalPlayerScoreFailedEvent
	{
		[CompilerGenerated]
		 add { } //Length: 261
		[CompilerGenerated]
		 remove { } //Length: 261
	}

	[Obsolete("RequestLocalPlayerScoreSucceededEvent is deprecated. Use RequestLocalPlayerScoreCompleted instead.")]
	public static event Action<String, Int32, Int64> RequestLocalPlayerScoreSucceededEvent
	{
		[CompilerGenerated]
		 add { } //Length: 261
		[CompilerGenerated]
		 remove { } //Length: 261
	}

	public static event Action<AGSRequestPercentilesResponse> RequestPercentileRanksCompleted
	{
		[CompilerGenerated]
		 add { } //Length: 261
		[CompilerGenerated]
		 remove { } //Length: 261
	}

	[Obsolete("RequestPercentileRanksFailedEvent is deprecated. Use RequestPercentileRanksCompleted instead.")]
	public static event Action<String, String> RequestPercentileRanksFailedEvent
	{
		[CompilerGenerated]
		 add { } //Length: 261
		[CompilerGenerated]
		 remove { } //Length: 261
	}

	public static event Action<AGSRequestPercentilesForPlayerResponse> RequestPercentileRanksForPlayerCompleted
	{
		[CompilerGenerated]
		 add { } //Length: 261
		[CompilerGenerated]
		 remove { } //Length: 261
	}

	[Obsolete("RequestPercentileRanksSucceededEvent is deprecated. Use RequestPercentileRanksCompleted instead.")]
	public static event Action<AGSLeaderboard, List`1<AGSLeaderboardPercentile>, Int32> RequestPercentileRanksSucceededEvent
	{
		[CompilerGenerated]
		 add { } //Length: 261
		[CompilerGenerated]
		 remove { } //Length: 261
	}

	public static event Action<AGSRequestScoreForPlayerResponse> RequestScoreForPlayerCompleted
	{
		[CompilerGenerated]
		 add { } //Length: 261
		[CompilerGenerated]
		 remove { } //Length: 261
	}

	public static event Action<AGSRequestScoresResponse> RequestScoresCompleted
	{
		[CompilerGenerated]
		 add { } //Length: 261
		[CompilerGenerated]
		 remove { } //Length: 261
	}

	public static event Action<AGSSubmitScoreResponse> SubmitScoreCompleted
	{
		[CompilerGenerated]
		 add { } //Length: 257
		[CompilerGenerated]
		 remove { } //Length: 257
	}

	[Obsolete("SubmitScoreFailedEvent is deprecated. Use SubmitScoreCompleted instead.")]
	public static event Action<String, String> SubmitScoreFailedEvent
	{
		[CompilerGenerated]
		 add { } //Length: 261
		[CompilerGenerated]
		 remove { } //Length: 261
	}

	[Obsolete("SubmitScoreSucceededEvent is deprecated. Use SubmitScoreCompleted instead.")]
	public static event Action<String> SubmitScoreSucceededEvent
	{
		[CompilerGenerated]
		 add { } //Length: 261
		[CompilerGenerated]
		 remove { } //Length: 261
	}

	private static AGSLeaderboardsClient() { }

	public AGSLeaderboardsClient() { }

	[CompilerGenerated]
	public static void add_RequestLeaderboardsCompleted(Action<AGSRequestLeaderboardsResponse> value) { }

	[CompilerGenerated]
	public static void add_RequestLeaderboardsFailedEvent(Action<String> value) { }

	[CompilerGenerated]
	public static void add_RequestLeaderboardsSucceededEvent(Action<List`1<AGSLeaderboard>> value) { }

	[CompilerGenerated]
	public static void add_RequestLocalPlayerScoreCompleted(Action<AGSRequestScoreResponse> value) { }

	[CompilerGenerated]
	public static void add_RequestLocalPlayerScoreFailedEvent(Action<String, String> value) { }

	[CompilerGenerated]
	public static void add_RequestLocalPlayerScoreSucceededEvent(Action<String, Int32, Int64> value) { }

	[CompilerGenerated]
	public static void add_RequestPercentileRanksCompleted(Action<AGSRequestPercentilesResponse> value) { }

	[CompilerGenerated]
	public static void add_RequestPercentileRanksFailedEvent(Action<String, String> value) { }

	[CompilerGenerated]
	public static void add_RequestPercentileRanksForPlayerCompleted(Action<AGSRequestPercentilesForPlayerResponse> value) { }

	[CompilerGenerated]
	public static void add_RequestPercentileRanksSucceededEvent(Action<AGSLeaderboard, List`1<AGSLeaderboardPercentile>, Int32> value) { }

	[CompilerGenerated]
	public static void add_RequestScoreForPlayerCompleted(Action<AGSRequestScoreForPlayerResponse> value) { }

	[CompilerGenerated]
	public static void add_RequestScoresCompleted(Action<AGSRequestScoresResponse> value) { }

	[CompilerGenerated]
	public static void add_SubmitScoreCompleted(Action<AGSSubmitScoreResponse> value) { }

	[CompilerGenerated]
	public static void add_SubmitScoreFailedEvent(Action<String, String> value) { }

	[CompilerGenerated]
	public static void add_SubmitScoreSucceededEvent(Action<String> value) { }

	[CompilerGenerated]
	public static void remove_RequestLeaderboardsCompleted(Action<AGSRequestLeaderboardsResponse> value) { }

	[CompilerGenerated]
	public static void remove_RequestLeaderboardsFailedEvent(Action<String> value) { }

	[CompilerGenerated]
	public static void remove_RequestLeaderboardsSucceededEvent(Action<List`1<AGSLeaderboard>> value) { }

	[CompilerGenerated]
	public static void remove_RequestLocalPlayerScoreCompleted(Action<AGSRequestScoreResponse> value) { }

	[CompilerGenerated]
	public static void remove_RequestLocalPlayerScoreFailedEvent(Action<String, String> value) { }

	[CompilerGenerated]
	public static void remove_RequestLocalPlayerScoreSucceededEvent(Action<String, Int32, Int64> value) { }

	[CompilerGenerated]
	public static void remove_RequestPercentileRanksCompleted(Action<AGSRequestPercentilesResponse> value) { }

	[CompilerGenerated]
	public static void remove_RequestPercentileRanksFailedEvent(Action<String, String> value) { }

	[CompilerGenerated]
	public static void remove_RequestPercentileRanksForPlayerCompleted(Action<AGSRequestPercentilesForPlayerResponse> value) { }

	[CompilerGenerated]
	public static void remove_RequestPercentileRanksSucceededEvent(Action<AGSLeaderboard, List`1<AGSLeaderboardPercentile>, Int32> value) { }

	[CompilerGenerated]
	public static void remove_RequestScoreForPlayerCompleted(Action<AGSRequestScoreForPlayerResponse> value) { }

	[CompilerGenerated]
	public static void remove_RequestScoresCompleted(Action<AGSRequestScoresResponse> value) { }

	[CompilerGenerated]
	public static void remove_SubmitScoreCompleted(Action<AGSSubmitScoreResponse> value) { }

	[CompilerGenerated]
	public static void remove_SubmitScoreFailedEvent(Action<String, String> value) { }

	[CompilerGenerated]
	public static void remove_SubmitScoreSucceededEvent(Action<String> value) { }

	public static void RequestLeaderboards(int userData = 0) { }

	public static void RequestLeaderboardsFailed(string json) { }

	public static void RequestLeaderboardsSucceeded(string json) { }

	public static void RequestLocalPlayerScore(string leaderboardId, LeaderboardScope scope, int userData = 0) { }

	public static void RequestLocalPlayerScoreFailed(string json) { }

	public static void RequestLocalPlayerScoreSucceeded(string json) { }

	public static void RequestPercentileRanks(string leaderboardId, LeaderboardScope scope, int userData = 0) { }

	public static void RequestPercentileRanksFailed(string json) { }

	public static void RequestPercentileRanksForPlayer(string leaderboardId, string playerId, LeaderboardScope scope, int userData = 0) { }

	public static void RequestPercentileRanksForPlayerComplete(string json) { }

	public static void RequestPercentileRanksSucceeded(string json) { }

	public static void RequestScoreForPlayer(string leaderboardId, string playerId, LeaderboardScope scope, int userData = 0) { }

	public static void RequestScoreForPlayerComplete(string json) { }

	public static void RequestScores(string leaderboardId, LeaderboardScope scope, int userData = 0) { }

	public static void RequestScoresFailed(string json) { }

	public static void RequestScoresSucceeded(string json) { }

	public static void ShowLeaderboardsOverlay() { }

	public static void SubmitScore(string leaderboardId, long score, int userData = 0) { }

	public static void SubmitScoreFailed(string json) { }

	public static void SubmitScoreSucceeded(string json) { }

}
