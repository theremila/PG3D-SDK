//Type is in global namespace

public class AGSRequestScoreForPlayerResponse : AGSRequestScoreResponse
{
	public string playerId; //Field offset: 0x38

	public AGSRequestScoreForPlayerResponse() { }

	public static AGSRequestScoreForPlayerResponse FromJSON(string json) { }

	public static AGSRequestScoreForPlayerResponse GetBlankResponseWithError(string error, string leaderboardId = "", string playerId = "", LeaderboardScope scope = 0, int userData = 0) { }

	public static AGSRequestScoreForPlayerResponse GetPlatformNotSupportedResponse(string leaderboardId, string playerId, LeaderboardScope scope, int userData) { }

}
