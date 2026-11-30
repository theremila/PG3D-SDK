//Type is in global namespace

public class AGSUpdateAchievementResponse : AGSRequestResponse
{
	public string achievementId; //Field offset: 0x20

	public AGSUpdateAchievementResponse() { }

	public static AGSUpdateAchievementResponse FromJSON(string json) { }

	public static AGSUpdateAchievementResponse GetBlankResponseWithError(string error, string achievementId = "", int userData = 0) { }

	public static AGSUpdateAchievementResponse GetPlatformNotSupportedResponse(string achievementId, int userData) { }

}
