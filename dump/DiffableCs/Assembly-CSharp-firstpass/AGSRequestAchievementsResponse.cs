//Type is in global namespace

public class AGSRequestAchievementsResponse : AGSRequestResponse
{
	public List<AGSAchievement> achievements; //Field offset: 0x20

	public AGSRequestAchievementsResponse() { }

	public static AGSRequestAchievementsResponse FromJSON(string json) { }

	public static AGSRequestAchievementsResponse GetBlankResponseWithError(string error, int userData = 0) { }

	public static AGSRequestAchievementsResponse GetPlatformNotSupportedResponse(int userData) { }

}
