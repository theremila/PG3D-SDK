//Type is in global namespace

public class AGSSubmitScoreResponse : AGSRequestResponse
{
	public string leaderboardId; //Field offset: 0x20

	public AGSSubmitScoreResponse() { }

	public static AGSSubmitScoreResponse FromJSON(string json) { }

	public static AGSSubmitScoreResponse GetBlankResponseWithError(string error, string leaderboardId = "", int userData = 0) { }

	public static AGSSubmitScoreResponse GetPlatformNotSupportedResponse(string leaderboardId, int userData) { }

}
