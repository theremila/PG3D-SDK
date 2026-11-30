//Type is in global namespace

public class AGSRequestAchievementsForPlayerResponse : AGSRequestAchievementsResponse
{
	public string playerId; //Field offset: 0x28

	public AGSRequestAchievementsForPlayerResponse() { }

	public static AGSRequestAchievementsForPlayerResponse FromJSON(string json) { }

	public static AGSRequestAchievementsForPlayerResponse GetBlankResponseWithError(string error, string playerId = "", int userData = 0) { }

	public static AGSRequestAchievementsForPlayerResponse GetPlatformNotSupportedResponse(string playerId, int userData) { }

}
