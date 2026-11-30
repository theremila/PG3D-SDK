//Type is in global namespace

public class AGSRequestScoresResponse : AGSRequestResponse
{
	public string leaderboardId; //Field offset: 0x20
	public AGSLeaderboard leaderboard; //Field offset: 0x28
	public LeaderboardScope scope; //Field offset: 0x30
	public List<AGSScore> scores; //Field offset: 0x38

	public AGSRequestScoresResponse() { }

	public static AGSRequestScoresResponse FromJSON(string json) { }

	public static AGSRequestScoresResponse GetBlankResponseWithError(string error, string leaderboardId = "", LeaderboardScope scope = 0, int userData = 0) { }

	public static AGSRequestScoresResponse GetPlatformNotSupportedResponse(string leaderboardId, LeaderboardScope scope, int userData) { }

}
