//Type is in global namespace

public class AGSRequestPercentilesResponse : AGSRequestResponse
{
	public string leaderboardId; //Field offset: 0x20
	public AGSLeaderboard leaderboard; //Field offset: 0x28
	public List<AGSLeaderboardPercentile> percentiles; //Field offset: 0x30
	public int userIndex; //Field offset: 0x38
	public LeaderboardScope scope; //Field offset: 0x3C

	public AGSRequestPercentilesResponse() { }

	public static AGSRequestPercentilesResponse FromJSON(string json) { }

	public static AGSRequestPercentilesResponse GetBlankResponseWithError(string error, string leaderboardId = "", LeaderboardScope scope = 0, int userData = 0) { }

	public static AGSRequestPercentilesResponse GetPlatformNotSupportedResponse(string leaderboardId, LeaderboardScope scope, int userData) { }

}
