//Type is in global namespace

public class AGSRequestPercentilesForPlayerResponse : AGSRequestPercentilesResponse
{
	public string playerId; //Field offset: 0x40

	public AGSRequestPercentilesForPlayerResponse() { }

	public static AGSRequestPercentilesForPlayerResponse FromJSON(string json) { }

	public static AGSRequestPercentilesForPlayerResponse GetBlankResponseWithError(string error, string leaderboardId = "", string playerId = "", LeaderboardScope scope = 0, int userData = 0) { }

	public static AGSRequestPercentilesForPlayerResponse GetPlatformNotSupportedResponse(string leaderboardId, string playerId, LeaderboardScope scope, int userData) { }

}
