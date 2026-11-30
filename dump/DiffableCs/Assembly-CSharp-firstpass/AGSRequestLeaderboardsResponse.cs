//Type is in global namespace

public class AGSRequestLeaderboardsResponse : AGSRequestResponse
{
	public List<AGSLeaderboard> leaderboards; //Field offset: 0x20

	public AGSRequestLeaderboardsResponse() { }

	public static AGSRequestLeaderboardsResponse FromJSON(string json) { }

	public static AGSRequestLeaderboardsResponse GetBlankResponseWithError(string error, int userData = 0) { }

	public static AGSRequestLeaderboardsResponse GetPlatformNotSupportedResponse(int userData) { }

}
