//Type is in global namespace

public class AGSRequestScoreResponse : AGSRequestResponse
{
	public string leaderboardId; //Field offset: 0x20
	public LeaderboardScope scope; //Field offset: 0x28
	public int rank; //Field offset: 0x2C
	public long score; //Field offset: 0x30

	public AGSRequestScoreResponse() { }

	public static AGSRequestScoreResponse FromJSON(string json) { }

	public static AGSRequestScoreResponse GetBlankResponseWithError(string error, string leaderboardId = "", LeaderboardScope scope = 0, int userData = 0) { }

	public static AGSRequestScoreResponse GetPlatformNotSupportedResponse(string leaderboardId, LeaderboardScope scope, int userData) { }

}
